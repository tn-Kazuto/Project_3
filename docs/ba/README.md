# Bộ tài liệu BA — James Thew Culinary Portal

**Phiên bản:** 1.0  
**Ngày lập:** 15-12-2026  
**Cơ sở:** rà soát mã nguồn, cấu hình triển khai và tài liệu hiện có trong repository.

## Danh mục

| Tài liệu | Nội dung |
|---|---|
| [SRS](./SRS.md) | Bối cảnh, phạm vi, actor, yêu cầu chức năng/phi chức năng, quy tắc nghiệp vụ, giả định và điểm cần xác nhận. |
| [Use Case](./UseCases.md) | Actor, sơ đồ tương tác và luồng chính/ngoại lệ cho các nghiệp vụ cốt lõi. |
| [Test Case](./TestCases.md) | Bộ kiểm thử thủ công có ID, dữ liệu, bước thực hiện, kết quả mong đợi và liên kết yêu cầu. Trạng thái mặc định là chưa chạy. |
| [ERD](./ERD.md) | Mô hình dữ liệu theo service đang triển khai, quan hệ liên service và schema legacy dùng để chuyển đổi dữ liệu. |

## Cách đọc và phạm vi xác nhận

Bộ tài liệu này lấy hành vi đang thể hiện trong source làm baseline. Các tài liệu srs.md, srsdetails/, James Thew Test Cases.md, PRODUCT.md và kế hoạch trong plans/ được dùng để tham khảo yêu cầu/ý định, không mặc định mọi nội dung trong đó đã được triển khai.

Khi có khác biệt, tài liệu ghi riêng:

- **Hiện trạng:** quan sát được từ route, controller, entity, DbContext và docker-compose.yml.
- **Yêu cầu/đề xuất:** mục tiêu nghiệp vụ hoặc tiêu chí chất lượng cần xác nhận, không phải kết quả đã kiểm thử.
- **Điểm cần xác nhận:** quyết định nghiệp vụ chưa thể kết luận chỉ từ source.

ERD mô tả hai góc nhìn: dữ liệu do từng service sở hữu khi chạy theo Compose và mô hình ApplicationDbContext legacy còn được dùng làm nguồn import. ID người dùng/công thức giữa các service thường là tham chiếu logic, không phải khóa ngoại SQL.

## Tài liệu nguồn trong repository

- [README](../../README.md), [PRODUCT](../../PRODUCT.md), [SRS gốc](../../srs.md)
- [SRS chi tiết](../../srsdetails/files/README.md)
- [Các test case hiện có](../../James%20Thew%20Test%20Cases.md)
- [Cấu hình service và database](../../docker-compose.yml)
