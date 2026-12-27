#!/usr/bin/env node
/**
 * Zero-dependency local HTTP benchmark for NET-Tutos MVP stack.
 * Measures real throughput (RPS), error rate, and p50/p95/p99 latency against a live URL.
 *
 * Usage:
 *   node scripts/bench-local.mjs --base-url http://127.0.0.1:5000 --out bench-results.json
 */

import fs from 'node:fs';
import os from 'node:os';
import { performance } from 'node:perf_hooks';

function parseArgs(argv) {
  const opts = {
    baseUrl: 'http://127.0.0.1:5000',
    out: '',
    mdOut: '',
    concurrency: 8,
    requests: 40,
    runnerRequests: 12,
  };
  for (let i = 0; i < argv.length; i++) {
    const a = argv[i];
    if (a === '--base-url' && argv[i + 1]) opts.baseUrl = argv[++i].replace(/\/$/, '');
    else if (a === '--out' && argv[i + 1]) opts.out = argv[++i];
    else if (a === '--md-out' && argv[i + 1]) opts.mdOut = argv[++i];
    else if (a === '--concurrency' && argv[i + 1]) opts.concurrency = Number(argv[++i]);
    else if (a === '--requests' && argv[i + 1]) opts.requests = Number(argv[++i]);
    else if (a === '--runner-requests' && argv[i + 1]) opts.runnerRequests = Number(argv[++i]);
  }
  return opts;
}

function percentile(sorted, p) {
  if (!sorted.length) return 0;
  const idx = Math.min(sorted.length - 1, Math.max(0, Math.ceil((p / 100) * sorted.length) - 1));
  return Math.round(sorted[idx] * 100) / 100;
}

async function runScenario({ name, url, method = 'GET', headers = {}, body = undefined, bodyFactory = undefined, requests, concurrency }) {
  const latencies = [];
  let okCount = 0;
  let errCount = 0;
  const statusCounts = {};
  let nextIdx = 0;

  // One warmup request to separate cold JIT/connection setup from steady-state measurements.
  const warmupStart = performance.now();
  if (!bodyFactory) {
    try {
      const res = await fetch(url, { method, headers, body, signal: AbortSignal.timeout(20000) });
      await res.arrayBuffer();
    } catch {
      // Ignore warmup failure; real run records errors.
    }
  }
  const warmupMs = bodyFactory ? 0 : Math.round((performance.now() - warmupStart) * 100) / 100;

  const startedAt = performance.now();
  const workers = Array.from({ length: Math.min(concurrency, requests) }, async () => {
    while (true) {
      const idx = nextIdx++;
      if (idx >= requests) break;
      const payload = bodyFactory ? bodyFactory(idx) : body;
      const t0 = performance.now();
      try {
        const res = await fetch(url, { method, headers, body: payload, signal: AbortSignal.timeout(20000) });
        await res.arrayBuffer();
        const elapsed = performance.now() - t0;
        latencies.push(elapsed);
        const key = String(res.status);
        statusCounts[key] = (statusCounts[key] || 0) + 1;
        if (res.status >= 200 && res.status < 400) okCount++;
        else errCount++;
      } catch {
        const elapsed = performance.now() - t0;
        latencies.push(elapsed);
        statusCounts.network_error = (statusCounts.network_error || 0) + 1;
        errCount++;
      }
    }
  });

  await Promise.all(workers);
  const totalMs = Math.max(1, performance.now() - startedAt);
  latencies.sort((a, b) => a - b);
  const rps = Math.round((requests / (totalMs / 1000)) * 100) / 100;
  const errorRatePct = Math.round((errCount / requests) * 10000) / 100;

  return {
    name,
    url,
    method,
    requests,
    concurrency: Math.min(concurrency, requests),
    warmupMs,
    durationMs: Math.round(totalMs * 100) / 100,
    rps,
    okCount,
    errCount,
    errorRatePct,
    p50Ms: percentile(latencies, 50),
    p95Ms: percentile(latencies, 95),
    p99Ms: percentile(latencies, 99),
    minMs: latencies.length ? Math.round(latencies[0] * 100) / 100 : 0,
    maxMs: latencies.length ? Math.round(latencies[latencies.length - 1] * 100) / 100 : 0,
    statusCounts,
  };
}

function toMarkdown(report) {
  const lines = [
    `Measured at \`${report.timestamp}\` against \`${report.baseUrl}\` on ${report.host.cpus} vCPU (${report.host.cpuModel}), ${report.host.totalMemGb} GB RAM (Node ${report.host.nodeVersion}).`,
    '',
    '| Scenario | Req (Conc) | Warmup (ms) | RPS | Error % | p50 (ms) | p95 (ms) | p99 (ms) |',
    '| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |',
  ];
  for (const s of report.scenarios) {
    lines.push(
      `| ${s.name} | ${s.requests} (${s.concurrency}) | ${s.warmupMs} | **${s.rps}** | ${s.errorRatePct}% | ${s.p50Ms} | **${s.p95Ms}** | ${s.p99Ms} |`
    );
  }
  return lines.join('\n') + '\n';
}

async function main() {
  const opts = parseArgs(process.argv.slice(2));
  const jsonHeaders = { 'Content-Type': 'application/json' };
  const scenarios = [
    {
      name: 'Gateway /healthz',
      url: `${opts.baseUrl}/healthz`,
      requests: opts.requests,
      concurrency: opts.concurrency,
    },
    {
      name: 'Web SSR /?culture=en',
      url: `${opts.baseUrl}/?culture=en`,
      requests: opts.requests,
      concurrency: opts.concurrency,
    },
    {
      name: 'API /api/mobile/tutorials?culture=en',
      url: `${opts.baseUrl}/api/mobile/tutorials?culture=en`,
      requests: opts.requests,
      concurrency: opts.concurrency,
    },
    {
      name: 'SQL Sandbox /api/sql/execute',
      url: `${opts.baseUrl}/api/sql/execute`,
      method: 'POST',
      headers: jsonHeaders,
      body: JSON.stringify({ query: 'SELECT 1 AS ok, 42 AS answer;' }),
      requests: opts.requests,
      concurrency: opts.concurrency,
    },
    {
      name: 'Roslyn Runner /Playground/Execute (cold unique)',
      url: `${opts.baseUrl}/Playground/Execute`,
      method: 'POST',
      headers: jsonHeaders,
      bodyFactory: (i) => JSON.stringify({ code: `Console.WriteLine(${1000 + i} + ${Date.now() % 100});` }),
      requests: Math.min(4, opts.runnerRequests),
      concurrency: 1,
    },
    {
      name: 'Roslyn Runner /Playground/Execute (warm Redis cache)',
      url: `${opts.baseUrl}/Playground/Execute`,
      method: 'POST',
      headers: jsonHeaders,
      body: JSON.stringify({ code: 'Console.WriteLine(21 * 2);' }),
      requests: opts.runnerRequests,
      concurrency: Math.min(4, opts.concurrency),
    },
    {
      name: 'API /api/leaderboard?limit=10',
      url: `${opts.baseUrl}/api/leaderboard?limit=10`,
      requests: opts.requests,
      concurrency: opts.concurrency,
    },
    {
      name: 'Prometheus /metrics',
      url: `${opts.baseUrl}/metrics`,
      requests: Math.max(10, Math.floor(opts.requests / 2)),
      concurrency: Math.min(4, opts.concurrency),
    },
  ];

  const results = [];
  for (const s of scenarios) {
    const r = await runScenario(s);
    results.push(r);
  }

  const cpus = os.cpus();
  const report = {
    timestamp: new Date().toISOString(),
    baseUrl: opts.baseUrl,
    host: {
      platform: os.platform(),
      cpus: cpus.length,
      cpuModel: cpus[0]?.model?.trim() || 'unknown',
      totalMemGb: Math.round((os.totalmem() / 1024 ** 3) * 10) / 10,
      nodeVersion: process.version,
    },
    scenarios: results,
  };

  const md = toMarkdown(report);
  console.log(md);

  if (opts.out) {
    fs.writeFileSync(opts.out, JSON.stringify(report, null, 2) + '\n', 'utf8');
  }
  if (opts.mdOut) {
    fs.writeFileSync(opts.mdOut, md, 'utf8');
  }
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
