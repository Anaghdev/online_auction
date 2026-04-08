ALTER TABLE Products ADD SellerId NUMBER;
UPDATE Products SET SellerId = 1;
ALTER TABLE Products ADD CONSTRAINT fk_product_seller FOREIGN KEY (SellerId) REFERENCES Users(UserId);
COMMIT;
EXIT;
