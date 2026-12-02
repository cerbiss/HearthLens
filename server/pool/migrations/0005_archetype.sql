-- Measured comp stats for the Season 15 comp guides: each shared game records the comp guide its final board matched
-- (for example "undead_overflow"), or NULL. Older games and older app versions keep NULL. Run once, before deploying the
-- worker:
-- npx wrangler d1 execute hearthlens-pool --remote --file=migrations/0005_archetype.sql
ALTER TABLE g ADD COLUMN archetype TEXT;
