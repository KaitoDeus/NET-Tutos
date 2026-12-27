SELECT 'CREATE DATABASE nettutos_gamification_db'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'nettutos_gamification_db')\gexec
