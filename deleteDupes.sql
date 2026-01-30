-- First, check how many duplicates exist
SELECT GazId, COUNT(*) as DuplicateCount
FROM GeographicFeatures
GROUP BY GazId
HAVING COUNT(*) > 1
ORDER BY DuplicateCount DESC;

-- Preview which records will be deleted (keeps the one with lowest Id for each GazId)
SELECT gf.*
FROM GeographicFeatures gf
WHERE Id NOT IN (
    SELECT MIN(Id)
    FROM GeographicFeatures
    GROUP BY GazId
);

-- Delete duplicates (keeps the record with the lowest Id for each GazId)
DELETE FROM GeographicFeatures
WHERE Id NOT IN (
    SELECT MIN(Id)
    FROM GeographicFeatures
    GROUP BY GazId
);

-- Verify all duplicates are removed
SELECT GazId, COUNT(*) as Count
FROM GeographicFeatures
GROUP BY GazId
HAVING COUNT(*) > 1;