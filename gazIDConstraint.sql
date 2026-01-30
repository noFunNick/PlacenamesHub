-- Add unique constraint on GazId
ALTER TABLE GeographicFeatures
ADD CONSTRAINT UQ_GeographicFeatures_GazId UNIQUE (GazId);