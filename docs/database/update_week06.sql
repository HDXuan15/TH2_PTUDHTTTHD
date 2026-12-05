START TRANSACTION;
ALTER TABLE "Contracts" ADD "AttachmentUrl" character varying(500);

ALTER TABLE "Contracts" ADD "Description" character varying(1000);

ALTER TABLE "Contracts" ADD "TotalAmount" numeric(18,2) NOT NULL DEFAULT 0.0;

UPDATE "Contracts" SET "AttachmentUrl" = NULL, "Description" = 'Hợp đồng dịch vụ bảo trì CNTT 2026', "TotalAmount" = 50000000.0
WHERE "Id" = 1;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261129043408_AddContractDetails', '9.0.2');

COMMIT;

