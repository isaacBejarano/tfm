-- 1. Count current crops
SELECT COUNT(*) FROM public.tfm_crops;

-- 2. Delete all records
DELETE FROM public.tfm_crops WHERE true;

-- 3. Verify the count is 0 (all records deleted)
SELECT COUNT(*) FROM public.tfm_crops;
