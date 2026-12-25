# ID-LOGIN — Đăng nhập

- **Service / Thư mục:** `01-identity` — Identity - Auth - Users (backend)
- **Mã nguồn đối chiếu:** `backend/`
- **Tổng số test case:** **120** (`Critical`: 64 · `Major`: 56 · `Minor`: 0)
- **Trạng thái thực thi:** Tất cả `Untested` — giữ trống `Kết quả thực tế`, `Người thực hiện`, `Ngày thực hiện` cho đến khi QA thực thi trên bản build mục tiêu.

## Danh sách nhanh

| STT | ID/Mã kiểm thử | Tên kiểm thử | Mức độ ưu tiên | Đánh giá |
|---:|---|---|---|---|
| 1 | `ID-LOGIN-0001` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.active@example.com [ID-LOGIN-0001] | Critical | Untested |
| 2 | `ID-LOGIN-0002` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.ACTIVE@EXAMPLE.COM [ID-LOGIN-0002] | Critical | Untested |
| 3 | `ID-LOGIN-0003` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.active@example.com [ID-LOGIN-0003] | Critical | Untested |
| 4 | `ID-LOGIN-0004` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.active@example.com [ID-LOGIN-0004] | Critical | Untested |
| 5 | `ID-LOGIN-0005` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_member_active [ID-LOGIN-0005] | Critical | Untested |
| 6 | `ID-LOGIN-0006` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_MEMBER_ACTIVE [ID-LOGIN-0006] | Critical | Untested |
| 7 | `ID-LOGIN-0007` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_member_active [ID-LOGIN-0007] | Critical | Untested |
| 8 | `ID-LOGIN-0008` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_member_active [ID-LOGIN-0008] | Critical | Untested |
| 9 | `ID-LOGIN-0009` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.expired@example.com [ID-LOGIN-0009] | Critical | Untested |
| 10 | `ID-LOGIN-0010` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.EXPIRED@EXAMPLE.COM [ID-LOGIN-0010] | Critical | Untested |
| 11 | `ID-LOGIN-0011` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.expired@example.com [ID-LOGIN-0011] | Critical | Untested |
| 12 | `ID-LOGIN-0012` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.expired@example.com [ID-LOGIN-0012] | Critical | Untested |
| 13 | `ID-LOGIN-0013` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_member_expired [ID-LOGIN-0013] | Critical | Untested |
| 14 | `ID-LOGIN-0014` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_MEMBER_EXPIRED [ID-LOGIN-0014] | Critical | Untested |
| 15 | `ID-LOGIN-0015` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_member_expired [ID-LOGIN-0015] | Critical | Untested |
| 16 | `ID-LOGIN-0016` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_member_expired [ID-LOGIN-0016] | Critical | Untested |
| 17 | `ID-LOGIN-0017` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.chef@example.com [ID-LOGIN-0017] | Critical | Untested |
| 18 | `ID-LOGIN-0018` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.CHEF@EXAMPLE.COM [ID-LOGIN-0018] | Critical | Untested |
| 19 | `ID-LOGIN-0019` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.chef@example.com [ID-LOGIN-0019] | Critical | Untested |
| 20 | `ID-LOGIN-0020` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.chef@example.com [ID-LOGIN-0020] | Critical | Untested |
| 21 | `ID-LOGIN-0021` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_chef [ID-LOGIN-0021] | Critical | Untested |
| 22 | `ID-LOGIN-0022` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_CHEF [ID-LOGIN-0022] | Critical | Untested |
| 23 | `ID-LOGIN-0023` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_chef [ID-LOGIN-0023] | Critical | Untested |
| 24 | `ID-LOGIN-0024` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_chef [ID-LOGIN-0024] | Critical | Untested |
| 25 | `ID-LOGIN-0025` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.admin@example.com [ID-LOGIN-0025] | Critical | Untested |
| 26 | `ID-LOGIN-0026` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.ADMIN@EXAMPLE.COM [ID-LOGIN-0026] | Critical | Untested |
| 27 | `ID-LOGIN-0027` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.admin@example.com [ID-LOGIN-0027] | Critical | Untested |
| 28 | `ID-LOGIN-0028` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.admin@example.com [ID-LOGIN-0028] | Critical | Untested |
| 29 | `ID-LOGIN-0029` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_admin [ID-LOGIN-0029] | Critical | Untested |
| 30 | `ID-LOGIN-0030` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_ADMIN [ID-LOGIN-0030] | Critical | Untested |
| 31 | `ID-LOGIN-0031` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_admin [ID-LOGIN-0031] | Critical | Untested |
| 32 | `ID-LOGIN-0032` | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_admin [ID-LOGIN-0032] | Critical | Untested |
| 33 | `ID-LOGIN-0033` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=wrong [ID-LOGIN-0033] | Critical | Untested |
| 34 | `ID-LOGIN-0034` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=case-changed [ID-LOGIN-0034] | Critical | Untested |
| 35 | `ID-LOGIN-0035` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0035] | Critical | Untested |
| 36 | `ID-LOGIN-0036` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0036] | Critical | Untested |
| 37 | `ID-LOGIN-0037` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=wrong [ID-LOGIN-0037] | Critical | Untested |
| 38 | `ID-LOGIN-0038` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=case-changed [ID-LOGIN-0038] | Critical | Untested |
| 39 | `ID-LOGIN-0039` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=whitespace-suffix [ID-LOGIN-0039] | Critical | Untested |
| 40 | `ID-LOGIN-0040` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=old-password-after-change [ID-LOGIN-0040] | Critical | Untested |
| 41 | `ID-LOGIN-0041` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=wrong [ID-LOGIN-0041] | Critical | Untested |
| 42 | `ID-LOGIN-0042` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=case-changed [ID-LOGIN-0042] | Critical | Untested |
| 43 | `ID-LOGIN-0043` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0043] | Critical | Untested |
| 44 | `ID-LOGIN-0044` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0044] | Critical | Untested |
| 45 | `ID-LOGIN-0045` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=wrong [ID-LOGIN-0045] | Critical | Untested |
| 46 | `ID-LOGIN-0046` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=case-changed [ID-LOGIN-0046] | Critical | Untested |
| 47 | `ID-LOGIN-0047` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=whitespace-suffix [ID-LOGIN-0047] | Critical | Untested |
| 48 | `ID-LOGIN-0048` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=old-password-after-change [ID-LOGIN-0048] | Critical | Untested |
| 49 | `ID-LOGIN-0049` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=wrong [ID-LOGIN-0049] | Critical | Untested |
| 50 | `ID-LOGIN-0050` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=case-changed [ID-LOGIN-0050] | Critical | Untested |
| 51 | `ID-LOGIN-0051` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0051] | Critical | Untested |
| 52 | `ID-LOGIN-0052` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0052] | Critical | Untested |
| 53 | `ID-LOGIN-0053` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=wrong [ID-LOGIN-0053] | Critical | Untested |
| 54 | `ID-LOGIN-0054` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=case-changed [ID-LOGIN-0054] | Critical | Untested |
| 55 | `ID-LOGIN-0055` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=whitespace-suffix [ID-LOGIN-0055] | Critical | Untested |
| 56 | `ID-LOGIN-0056` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=old-password-after-change [ID-LOGIN-0056] | Critical | Untested |
| 57 | `ID-LOGIN-0057` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=wrong [ID-LOGIN-0057] | Critical | Untested |
| 58 | `ID-LOGIN-0058` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=case-changed [ID-LOGIN-0058] | Critical | Untested |
| 59 | `ID-LOGIN-0059` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0059] | Critical | Untested |
| 60 | `ID-LOGIN-0060` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0060] | Critical | Untested |
| 61 | `ID-LOGIN-0061` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=wrong [ID-LOGIN-0061] | Critical | Untested |
| 62 | `ID-LOGIN-0062` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=case-changed [ID-LOGIN-0062] | Critical | Untested |
| 63 | `ID-LOGIN-0063` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=whitespace-suffix [ID-LOGIN-0063] | Critical | Untested |
| 64 | `ID-LOGIN-0064` | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=old-password-after-change [ID-LOGIN-0064] | Critical | Untested |
| 65 | `ID-LOGIN-0065` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=valid-format-password [ID-LOGIN-0065] | Major | Untested |
| 66 | `ID-LOGIN-0066` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=wrong-password [ID-LOGIN-0066] | Major | Untested |
| 67 | `ID-LOGIN-0067` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=empty-password [ID-LOGIN-0067] | Major | Untested |
| 68 | `ID-LOGIN-0068` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=valid-format-password [ID-LOGIN-0068] | Major | Untested |
| 69 | `ID-LOGIN-0069` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=wrong-password [ID-LOGIN-0069] | Major | Untested |
| 70 | `ID-LOGIN-0070` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=empty-password [ID-LOGIN-0070] | Major | Untested |
| 71 | `ID-LOGIN-0071` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=valid-format-password [ID-LOGIN-0071] | Major | Untested |
| 72 | `ID-LOGIN-0072` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=wrong-password [ID-LOGIN-0072] | Major | Untested |
| 73 | `ID-LOGIN-0073` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=empty-password [ID-LOGIN-0073] | Major | Untested |
| 74 | `ID-LOGIN-0074` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=valid-format-password [ID-LOGIN-0074] | Major | Untested |
| 75 | `ID-LOGIN-0075` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=wrong-password [ID-LOGIN-0075] | Major | Untested |
| 76 | `ID-LOGIN-0076` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=empty-password [ID-LOGIN-0076] | Major | Untested |
| 77 | `ID-LOGIN-0077` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=valid-format-password [ID-LOGIN-0077] | Major | Untested |
| 78 | `ID-LOGIN-0078` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=wrong-password [ID-LOGIN-0078] | Major | Untested |
| 79 | `ID-LOGIN-0079` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=empty-password [ID-LOGIN-0079] | Major | Untested |
| 80 | `ID-LOGIN-0080` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=valid-format-password [ID-LOGIN-0080] | Major | Untested |
| 81 | `ID-LOGIN-0081` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=wrong-password [ID-LOGIN-0081] | Major | Untested |
| 82 | `ID-LOGIN-0082` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=empty-password [ID-LOGIN-0082] | Major | Untested |
| 83 | `ID-LOGIN-0083` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=valid-format-password [ID-LOGIN-0083] | Major | Untested |
| 84 | `ID-LOGIN-0084` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=wrong-password [ID-LOGIN-0084] | Major | Untested |
| 85 | `ID-LOGIN-0085` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=empty-password [ID-LOGIN-0085] | Major | Untested |
| 86 | `ID-LOGIN-0086` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=valid-format-password [ID-LOGIN-0086] | Major | Untested |
| 87 | `ID-LOGIN-0087` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=wrong-password [ID-LOGIN-0087] | Major | Untested |
| 88 | `ID-LOGIN-0088` | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=empty-password [ID-LOGIN-0088] | Major | Untested |
| 89 | `ID-LOGIN-0089` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier omitted [ID-LOGIN-0089] | Major | Untested |
| 90 | `ID-LOGIN-0090` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier whitespace [ID-LOGIN-0090] | Major | Untested |
| 91 | `ID-LOGIN-0091` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password omitted [ID-LOGIN-0091] | Major | Untested |
| 92 | `ID-LOGIN-0092` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password empty [ID-LOGIN-0092] | Major | Untested |
| 93 | `ID-LOGIN-0093` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password whitespace [ID-LOGIN-0093] | Major | Untested |
| 94 | `ID-LOGIN-0094` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — null JSON body [ID-LOGIN-0094] | Major | Untested |
| 95 | `ID-LOGIN-0095` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — malformed JSON [ID-LOGIN-0095] | Major | Untested |
| 96 | `ID-LOGIN-0096` | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier SQL injection literal [ID-LOGIN-0096] | Major | Untested |
| 97 | `ID-LOGIN-0097` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0097] | Major | Untested |
| 98 | `ID-LOGIN-0098` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0098] | Major | Untested |
| 99 | `ID-LOGIN-0099` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0099] | Major | Untested |
| 100 | `ID-LOGIN-0100` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0100] | Major | Untested |
| 101 | `ID-LOGIN-0101` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0101] | Major | Untested |
| 102 | `ID-LOGIN-0102` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0102] | Major | Untested |
| 103 | `ID-LOGIN-0103` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0103] | Major | Untested |
| 104 | `ID-LOGIN-0104` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0104] | Major | Untested |
| 105 | `ID-LOGIN-0105` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0105] | Major | Untested |
| 106 | `ID-LOGIN-0106` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0106] | Major | Untested |
| 107 | `ID-LOGIN-0107` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0107] | Major | Untested |
| 108 | `ID-LOGIN-0108` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0108] | Major | Untested |
| 109 | `ID-LOGIN-0109` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0109] | Major | Untested |
| 110 | `ID-LOGIN-0110` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0110] | Major | Untested |
| 111 | `ID-LOGIN-0111` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0111] | Major | Untested |
| 112 | `ID-LOGIN-0112` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0112] | Major | Untested |
| 113 | `ID-LOGIN-0113` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0113] | Major | Untested |
| 114 | `ID-LOGIN-0114` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0114] | Major | Untested |
| 115 | `ID-LOGIN-0115` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0115] | Major | Untested |
| 116 | `ID-LOGIN-0116` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0116] | Major | Untested |
| 117 | `ID-LOGIN-0117` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0117] | Major | Untested |
| 118 | `ID-LOGIN-0118` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0118] | Major | Untested |
| 119 | `ID-LOGIN-0119` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0119] | Major | Untested |
| 120 | `ID-LOGIN-0120` | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0120] | Major | Untested |

## Chi tiết test case (đủ 14 phần tử)

### 1. ID-LOGIN-0001 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.active@example.com [ID-LOGIN-0001]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 1 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0001 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.active@example.com [ID-LOGIN-0001] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=exact; value=qa.active@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.active@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=exact; value=qa.active@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.active@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 2. ID-LOGIN-0002 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.ACTIVE@EXAMPLE.COM [ID-LOGIN-0002]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 2 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0002 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.ACTIVE@EXAMPLE.COM [ID-LOGIN-0002] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=uppercase; value=QA.ACTIVE@EXAMPLE.COM'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.ACTIVE@EXAMPLE.COM]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=uppercase; value=QA.ACTIVE@EXAMPLE.COM; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.ACTIVE@EXAMPLE.COM] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 3. ID-LOGIN-0003 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.active@example.com [ID-LOGIN-0003]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 3 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0003 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.active@example.com [ID-LOGIN-0003] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=outer-spaces; value= qa.active@example.com '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.active@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=outer-spaces; value= qa.active@example.com ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.active@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 4. ID-LOGIN-0004 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.active@example.com [ID-LOGIN-0004]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 4 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0004 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.active@example.com [ID-LOGIN-0004] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=first-character-case; value=Qa.active@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.active@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=first-character-case; value=Qa.active@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.active@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 5. ID-LOGIN-0005 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_member_active [ID-LOGIN-0005]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 5 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0005 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_member_active [ID-LOGIN-0005] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=exact; value=qa_member_active'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_member_active]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=exact; value=qa_member_active; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_member_active] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 6. ID-LOGIN-0006 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_MEMBER_ACTIVE [ID-LOGIN-0006]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 6 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0006 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_MEMBER_ACTIVE [ID-LOGIN-0006] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=uppercase; value=QA_MEMBER_ACTIVE'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_MEMBER_ACTIVE]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=uppercase; value=QA_MEMBER_ACTIVE; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_MEMBER_ACTIVE] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 7. ID-LOGIN-0007 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_member_active [ID-LOGIN-0007]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 7 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0007 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_member_active [ID-LOGIN-0007] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=outer-spaces; value= qa_member_active '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_member_active]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=outer-spaces; value= qa_member_active ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_member_active] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 8. ID-LOGIN-0008 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_member_active [ID-LOGIN-0008]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 8 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0008 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_member_active [ID-LOGIN-0008] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=first-character-case; value=Qa_member_active'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_member_active]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=first-character-case; value=Qa_member_active; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_ACTIVE; token role=MEMBER_ACTIVE; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_ACTIVE with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_member_active] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 9. ID-LOGIN-0009 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.expired@example.com [ID-LOGIN-0009]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 9 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0009 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.expired@example.com [ID-LOGIN-0009] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=exact; value=qa.expired@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.expired@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=exact; value=qa.expired@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.expired@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 10. ID-LOGIN-0010 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.EXPIRED@EXAMPLE.COM [ID-LOGIN-0010]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 10 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0010 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.EXPIRED@EXAMPLE.COM [ID-LOGIN-0010] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=uppercase; value=QA.EXPIRED@EXAMPLE.COM'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.EXPIRED@EXAMPLE.COM]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=uppercase; value=QA.EXPIRED@EXAMPLE.COM; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.EXPIRED@EXAMPLE.COM] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 11. ID-LOGIN-0011 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.expired@example.com [ID-LOGIN-0011]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 11 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0011 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.expired@example.com [ID-LOGIN-0011] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=outer-spaces; value= qa.expired@example.com '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.expired@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=outer-spaces; value= qa.expired@example.com ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.expired@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 12. ID-LOGIN-0012 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.expired@example.com [ID-LOGIN-0012]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 12 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0012 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.expired@example.com [ID-LOGIN-0012] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=first-character-case; value=Qa.expired@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.expired@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=first-character-case; value=Qa.expired@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.expired@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 13. ID-LOGIN-0013 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_member_expired [ID-LOGIN-0013]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 13 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0013 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_member_expired [ID-LOGIN-0013] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=exact; value=qa_member_expired'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_member_expired]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=exact; value=qa_member_expired; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_member_expired] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 14. ID-LOGIN-0014 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_MEMBER_EXPIRED [ID-LOGIN-0014]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 14 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0014 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_MEMBER_EXPIRED [ID-LOGIN-0014] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=uppercase; value=QA_MEMBER_EXPIRED'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_MEMBER_EXPIRED]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=uppercase; value=QA_MEMBER_EXPIRED; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_MEMBER_EXPIRED] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 15. ID-LOGIN-0015 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_member_expired [ID-LOGIN-0015]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 15 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0015 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_member_expired [ID-LOGIN-0015] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=outer-spaces; value= qa_member_expired '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_member_expired]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=outer-spaces; value= qa_member_expired ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_member_expired] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 16. ID-LOGIN-0016 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_member_expired [ID-LOGIN-0016]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 16 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0016 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_member_expired [ID-LOGIN-0016] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=first-character-case; value=Qa_member_expired'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_member_expired]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=first-character-case; value=Qa_member_expired; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=MEMBER_EXPIRED; token role=MEMBER_EXPIRED; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed MEMBER_EXPIRED with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_member_expired] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 17. ID-LOGIN-0017 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.chef@example.com [ID-LOGIN-0017]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 17 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0017 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.chef@example.com [ID-LOGIN-0017] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=exact; value=qa.chef@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.chef@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=exact; value=qa.chef@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.chef@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 18. ID-LOGIN-0018 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.CHEF@EXAMPLE.COM [ID-LOGIN-0018]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 18 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0018 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.CHEF@EXAMPLE.COM [ID-LOGIN-0018] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=uppercase; value=QA.CHEF@EXAMPLE.COM'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.CHEF@EXAMPLE.COM]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=uppercase; value=QA.CHEF@EXAMPLE.COM; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.CHEF@EXAMPLE.COM] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 19. ID-LOGIN-0019 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.chef@example.com [ID-LOGIN-0019]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 19 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0019 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.chef@example.com [ID-LOGIN-0019] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=outer-spaces; value= qa.chef@example.com '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.chef@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=outer-spaces; value= qa.chef@example.com ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.chef@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 20. ID-LOGIN-0020 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.chef@example.com [ID-LOGIN-0020]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 20 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0020 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.chef@example.com [ID-LOGIN-0020] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=first-character-case; value=Qa.chef@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.chef@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=first-character-case; value=Qa.chef@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.chef@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 21. ID-LOGIN-0021 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_chef [ID-LOGIN-0021]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 21 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0021 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_chef [ID-LOGIN-0021] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=exact; value=qa_chef'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_chef]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=exact; value=qa_chef; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_chef] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 22. ID-LOGIN-0022 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_CHEF [ID-LOGIN-0022]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 22 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0022 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_CHEF [ID-LOGIN-0022] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=uppercase; value=QA_CHEF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_CHEF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=uppercase; value=QA_CHEF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_CHEF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 23. ID-LOGIN-0023 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_chef [ID-LOGIN-0023]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 23 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0023 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_chef [ID-LOGIN-0023] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=outer-spaces; value= qa_chef '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_chef]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=outer-spaces; value= qa_chef ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_chef] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 24. ID-LOGIN-0024 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_chef [ID-LOGIN-0024]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 24 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0024 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed CHEF with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_chef [ID-LOGIN-0024] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=first-character-case; value=Qa_chef'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_chef]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=first-character-case; value=Qa_chef; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=CHEF; token role=CHEF; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed CHEF with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_chef] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 25. ID-LOGIN-0025 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.admin@example.com [ID-LOGIN-0025]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 25 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0025 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=exact; value=qa.admin@example.com [ID-LOGIN-0025] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=exact; value=qa.admin@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.admin@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=exact; value=qa.admin@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=exact; value=qa.admin@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 26. ID-LOGIN-0026 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.ADMIN@EXAMPLE.COM [ID-LOGIN-0026]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 26 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0026 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=uppercase; value=QA.ADMIN@EXAMPLE.COM [ID-LOGIN-0026] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=uppercase; value=QA.ADMIN@EXAMPLE.COM'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.ADMIN@EXAMPLE.COM]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=uppercase; value=QA.ADMIN@EXAMPLE.COM; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=uppercase; value=QA.ADMIN@EXAMPLE.COM] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 27. ID-LOGIN-0027 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.admin@example.com [ID-LOGIN-0027]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 27 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0027 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=outer-spaces; value= qa.admin@example.com [ID-LOGIN-0027] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=outer-spaces; value= qa.admin@example.com '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.admin@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=outer-spaces; value= qa.admin@example.com ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=outer-spaces; value= qa.admin@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 28. ID-LOGIN-0028 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.admin@example.com [ID-LOGIN-0028]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 28 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0028 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=email; mode=first-character-case; value=Qa.admin@example.com [ID-LOGIN-0028] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=email; mode=first-character-case; value=Qa.admin@example.com'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.admin@example.com]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=email; mode=first-character-case; value=Qa.admin@example.com; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=email; mode=first-character-case; value=Qa.admin@example.com] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 29. ID-LOGIN-0029 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_admin [ID-LOGIN-0029]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 29 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0029 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=exact; value=qa_admin [ID-LOGIN-0029] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=exact; value=qa_admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_admin]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=exact; value=qa_admin; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=exact; value=qa_admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 30. ID-LOGIN-0030 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_ADMIN [ID-LOGIN-0030]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 30 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0030 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=uppercase; value=QA_ADMIN [ID-LOGIN-0030] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=uppercase; value=QA_ADMIN'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_ADMIN]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=uppercase; value=QA_ADMIN; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=uppercase; value=QA_ADMIN] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 31. ID-LOGIN-0031 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_admin [ID-LOGIN-0031]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 31 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0031 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=outer-spaces; value= qa_admin [ID-LOGIN-0031] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=outer-spaces; value= qa_admin '. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_admin]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=outer-spaces; value= qa_admin ; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=outer-spaces; value= qa_admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 32. ID-LOGIN-0032 — Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_admin [ID-LOGIN-0032]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 32 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0032 |
| 3 | **Tên kiểm thử** | Đăng nhập hợp lệ & chuẩn hóa định danh [Seed ADMIN with BCrypt hash for QaPass#2026!] — identifierType=username; mode=first-character-case; value=Qa_admin [ID-LOGIN-0032] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login valid credentials' khi 'Email/username normalization across roles' bằng dữ liệu 'identifierType=username; mode=first-character-case; value=Qa_admin'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN with BCrypt hash for QaPass#2026! |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_admin]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN with BCrypt hash for QaPass#2026!; case input: identifierType=username; mode=first-character-case; value=Qa_admin; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; identity=ADMIN; token role=ADMIN; one refresh token; no password hash in response [Đối chiếu cho biến thể: Email/username normalization across roles: Seed ADMIN with BCrypt hash for QaPass#2026! — identifierType=username; mode=first-character-case; value=Qa_admin] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync; TokenService.GenerateJwtToken. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 33. ID-LOGIN-0033 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=wrong [ID-LOGIN-0033]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 33 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0033 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=wrong [ID-LOGIN-0033] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.active@example.com; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use email as identifier] Fixture values: Seed MEMBER_ACTIVE; use email as identifier; case input: identifier=qa.active@example.com; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 34. ID-LOGIN-0034 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=case-changed [ID-LOGIN-0034]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 34 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0034 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=case-changed [ID-LOGIN-0034] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.active@example.com; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use email as identifier] Fixture values: Seed MEMBER_ACTIVE; use email as identifier; case input: identifier=qa.active@example.com; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 35. ID-LOGIN-0035 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0035]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 35 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0035 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0035] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.active@example.com; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use email as identifier] Fixture values: Seed MEMBER_ACTIVE; use email as identifier; case input: identifier=qa.active@example.com; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 36. ID-LOGIN-0036 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0036]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 36 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0036 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use email as identifier] — identifier=qa.active@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0036] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.active@example.com; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use email as identifier] Fixture values: Seed MEMBER_ACTIVE; use email as identifier; case input: identifier=qa.active@example.com; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use email as identifier — identifier=qa.active@example.com; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 37. ID-LOGIN-0037 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=wrong [ID-LOGIN-0037]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 37 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0037 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=wrong [ID-LOGIN-0037] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_active; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use username as identifier] Fixture values: Seed MEMBER_ACTIVE; use username as identifier; case input: identifier=qa_member_active; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 38. ID-LOGIN-0038 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=case-changed [ID-LOGIN-0038]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 38 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0038 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=case-changed [ID-LOGIN-0038] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_active; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use username as identifier] Fixture values: Seed MEMBER_ACTIVE; use username as identifier; case input: identifier=qa_member_active; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 39. ID-LOGIN-0039 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=whitespace-suffix [ID-LOGIN-0039]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 39 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0039 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=whitespace-suffix [ID-LOGIN-0039] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_active; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use username as identifier] Fixture values: Seed MEMBER_ACTIVE; use username as identifier; case input: identifier=qa_member_active; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 40. ID-LOGIN-0040 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=old-password-after-change [ID-LOGIN-0040]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 40 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0040 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_ACTIVE · use username as identifier] — identifier=qa_member_active; passwordVariant=old-password-after-change [ID-LOGIN-0040] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_active; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_ACTIVE · use username as identifier] Fixture values: Seed MEMBER_ACTIVE; use username as identifier; case input: identifier=qa_member_active; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_ACTIVE · use username as identifier — identifier=qa_member_active; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 41. ID-LOGIN-0041 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=wrong [ID-LOGIN-0041]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 41 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0041 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=wrong [ID-LOGIN-0041] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.expired@example.com; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use email as identifier] Fixture values: Seed MEMBER_EXPIRED; use email as identifier; case input: identifier=qa.expired@example.com; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 42. ID-LOGIN-0042 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=case-changed [ID-LOGIN-0042]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 42 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0042 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=case-changed [ID-LOGIN-0042] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.expired@example.com; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use email as identifier] Fixture values: Seed MEMBER_EXPIRED; use email as identifier; case input: identifier=qa.expired@example.com; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 43. ID-LOGIN-0043 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0043]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 43 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0043 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0043] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.expired@example.com; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use email as identifier] Fixture values: Seed MEMBER_EXPIRED; use email as identifier; case input: identifier=qa.expired@example.com; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 44. ID-LOGIN-0044 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0044]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 44 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0044 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use email as identifier] — identifier=qa.expired@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0044] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.expired@example.com; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use email as identifier] Fixture values: Seed MEMBER_EXPIRED; use email as identifier; case input: identifier=qa.expired@example.com; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use email as identifier — identifier=qa.expired@example.com; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 45. ID-LOGIN-0045 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=wrong [ID-LOGIN-0045]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 45 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0045 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=wrong [ID-LOGIN-0045] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_expired; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use username as identifier] Fixture values: Seed MEMBER_EXPIRED; use username as identifier; case input: identifier=qa_member_expired; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 46. ID-LOGIN-0046 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=case-changed [ID-LOGIN-0046]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 46 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0046 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=case-changed [ID-LOGIN-0046] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_expired; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use username as identifier] Fixture values: Seed MEMBER_EXPIRED; use username as identifier; case input: identifier=qa_member_expired; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 47. ID-LOGIN-0047 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=whitespace-suffix [ID-LOGIN-0047]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 47 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0047 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=whitespace-suffix [ID-LOGIN-0047] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_expired; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use username as identifier] Fixture values: Seed MEMBER_EXPIRED; use username as identifier; case input: identifier=qa_member_expired; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 48. ID-LOGIN-0048 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=old-password-after-change [ID-LOGIN-0048]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 48 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0048 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed MEMBER_EXPIRED · use username as identifier] — identifier=qa_member_expired; passwordVariant=old-password-after-change [ID-LOGIN-0048] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_member_expired; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed MEMBER_EXPIRED · use username as identifier] Fixture values: Seed MEMBER_EXPIRED; use username as identifier; case input: identifier=qa_member_expired; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed MEMBER_EXPIRED · use username as identifier — identifier=qa_member_expired; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 49. ID-LOGIN-0049 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=wrong [ID-LOGIN-0049]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 49 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0049 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=wrong [ID-LOGIN-0049] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.chef@example.com; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use email as identifier] Fixture values: Seed CHEF; use email as identifier; case input: identifier=qa.chef@example.com; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 50. ID-LOGIN-0050 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=case-changed [ID-LOGIN-0050]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 50 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0050 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=case-changed [ID-LOGIN-0050] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.chef@example.com; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use email as identifier] Fixture values: Seed CHEF; use email as identifier; case input: identifier=qa.chef@example.com; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 51. ID-LOGIN-0051 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0051]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 51 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0051 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0051] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.chef@example.com; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use email as identifier] Fixture values: Seed CHEF; use email as identifier; case input: identifier=qa.chef@example.com; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 52. ID-LOGIN-0052 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0052]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 52 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0052 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use email as identifier] — identifier=qa.chef@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0052] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.chef@example.com; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use email as identifier] Fixture values: Seed CHEF; use email as identifier; case input: identifier=qa.chef@example.com; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use email as identifier — identifier=qa.chef@example.com; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 53. ID-LOGIN-0053 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=wrong [ID-LOGIN-0053]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 53 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0053 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=wrong [ID-LOGIN-0053] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_chef; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use username as identifier] Fixture values: Seed CHEF; use username as identifier; case input: identifier=qa_chef; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 54. ID-LOGIN-0054 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=case-changed [ID-LOGIN-0054]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 54 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0054 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=case-changed [ID-LOGIN-0054] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_chef; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use username as identifier] Fixture values: Seed CHEF; use username as identifier; case input: identifier=qa_chef; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 55. ID-LOGIN-0055 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=whitespace-suffix [ID-LOGIN-0055]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 55 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0055 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=whitespace-suffix [ID-LOGIN-0055] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_chef; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use username as identifier] Fixture values: Seed CHEF; use username as identifier; case input: identifier=qa_chef; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 56. ID-LOGIN-0056 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=old-password-after-change [ID-LOGIN-0056]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 56 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0056 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed CHEF · use username as identifier] — identifier=qa_chef; passwordVariant=old-password-after-change [ID-LOGIN-0056] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_chef; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed CHEF · use username as identifier] Fixture values: Seed CHEF; use username as identifier; case input: identifier=qa_chef; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed CHEF · use username as identifier — identifier=qa_chef; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 57. ID-LOGIN-0057 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=wrong [ID-LOGIN-0057]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 57 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0057 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=wrong [ID-LOGIN-0057] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.admin@example.com; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use email as identifier] Fixture values: Seed ADMIN; use email as identifier; case input: identifier=qa.admin@example.com; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 58. ID-LOGIN-0058 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=case-changed [ID-LOGIN-0058]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 58 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0058 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=case-changed [ID-LOGIN-0058] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.admin@example.com; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use email as identifier] Fixture values: Seed ADMIN; use email as identifier; case input: identifier=qa.admin@example.com; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 59. ID-LOGIN-0059 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0059]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 59 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0059 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=whitespace-suffix [ID-LOGIN-0059] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.admin@example.com; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use email as identifier] Fixture values: Seed ADMIN; use email as identifier; case input: identifier=qa.admin@example.com; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 60. ID-LOGIN-0060 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0060]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 60 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0060 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use email as identifier] — identifier=qa.admin@example.com; passwordVariant=old-password-after-change [ID-LOGIN-0060] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa.admin@example.com; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use email as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use email as identifier] Fixture values: Seed ADMIN; use email as identifier; case input: identifier=qa.admin@example.com; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use email as identifier — identifier=qa.admin@example.com; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 61. ID-LOGIN-0061 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=wrong [ID-LOGIN-0061]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 61 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0061 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=wrong [ID-LOGIN-0061] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_admin; passwordVariant=wrong'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=wrong]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use username as identifier] Fixture values: Seed ADMIN; use username as identifier; case input: identifier=qa_admin; passwordVariant=wrong; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic credentials error; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=wrong] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 62. ID-LOGIN-0062 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=case-changed [ID-LOGIN-0062]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 62 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0062 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=case-changed [ID-LOGIN-0062] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_admin; passwordVariant=case-changed'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=case-changed]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use username as identifier] Fixture values: Seed ADMIN; use username as identifier; case input: identifier=qa_admin; passwordVariant=case-changed; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is case-sensitive; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=case-changed] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 63. ID-LOGIN-0063 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=whitespace-suffix [ID-LOGIN-0063]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 63 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0063 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=whitespace-suffix [ID-LOGIN-0063] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_admin; passwordVariant=whitespace-suffix'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=whitespace-suffix]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use username as identifier] Fixture values: Seed ADMIN; use username as identifier; case input: identifier=qa_admin; passwordVariant=whitespace-suffix; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401; password is not trimmed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=whitespace-suffix] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 64. ID-LOGIN-0064 — Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=old-password-after-change [ID-LOGIN-0064]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 64 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0064 |
| 3 | **Tên kiểm thử** | Đăng nhập sai mật khẩu trên tài khoản có thực [Seed ADMIN · use username as identifier] — identifier=qa_admin; passwordVariant=old-password-after-change [ID-LOGIN-0064] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login invalid credentials' khi 'Known account with invalid password variant' bằng dữ liệu 'identifier=qa_admin; passwordVariant=old-password-after-change'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; use username as identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=old-password-after-change]. |
| 7 | **Dữ liệu để kiểm thử** | [Ngữ cảnh: Seed ADMIN · use username as identifier] Fixture values: Seed ADMIN; use username as identifier; case input: identifier=qa_admin; passwordVariant=old-password-after-change; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 after password changed; no new refresh token; no email/account enumeration [Đối chiếu cho biến thể: Known account with invalid password variant: Seed ADMIN · use username as identifier — identifier=qa_admin; passwordVariant=old-password-after-change] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Critical |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 65. ID-LOGIN-0065 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=valid-format-password [ID-LOGIN-0065]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 65 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0065 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=valid-format-password [ID-LOGIN-0065] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=unknown email; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown email; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=unknown email; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown email; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 66. ID-LOGIN-0066 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=wrong-password [ID-LOGIN-0066]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 66 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0066 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=wrong-password [ID-LOGIN-0066] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=unknown email; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown email; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=unknown email; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown email; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 67. ID-LOGIN-0067 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=empty-password [ID-LOGIN-0067]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 67 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0067 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown email; passwordCase=empty-password [ID-LOGIN-0067] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=unknown email; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown email; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=unknown email; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown email; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 68. ID-LOGIN-0068 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=valid-format-password [ID-LOGIN-0068]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 68 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0068 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=valid-format-password [ID-LOGIN-0068] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=unknown username; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown username; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=unknown username; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown username; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 69. ID-LOGIN-0069 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=wrong-password [ID-LOGIN-0069]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 69 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0069 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=wrong-password [ID-LOGIN-0069] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=unknown username; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown username; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=unknown username; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown username; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 70. ID-LOGIN-0070 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=empty-password [ID-LOGIN-0070]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 70 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0070 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=unknown username; passwordCase=empty-password [ID-LOGIN-0070] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=unknown username; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown username; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=unknown username; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=unknown username; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 71. ID-LOGIN-0071 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=valid-format-password [ID-LOGIN-0071]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 71 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0071 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=valid-format-password [ID-LOGIN-0071] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=valid-shaped absent email; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=valid-shaped absent email; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=valid-shaped absent email; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=valid-shaped absent email; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 72. ID-LOGIN-0072 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=wrong-password [ID-LOGIN-0072]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 72 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0072 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=wrong-password [ID-LOGIN-0072] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=valid-shaped absent email; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=valid-shaped absent email; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=valid-shaped absent email; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=valid-shaped absent email; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 73. ID-LOGIN-0073 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=empty-password [ID-LOGIN-0073]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 73 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0073 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=valid-shaped absent email; passwordCase=empty-password [ID-LOGIN-0073] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=valid-shaped absent email; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=valid-shaped absent email; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=valid-shaped absent email; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=valid-shaped absent email; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 74. ID-LOGIN-0074 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=valid-format-password [ID-LOGIN-0074]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 74 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0074 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=valid-format-password [ID-LOGIN-0074] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=SQL-like identifier; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=SQL-like identifier; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=SQL-like identifier; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=SQL-like identifier; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 75. ID-LOGIN-0075 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=wrong-password [ID-LOGIN-0075]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 75 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0075 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=wrong-password [ID-LOGIN-0075] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=SQL-like identifier; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=SQL-like identifier; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=SQL-like identifier; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=SQL-like identifier; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 76. ID-LOGIN-0076 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=empty-password [ID-LOGIN-0076]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 76 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0076 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=SQL-like identifier; passwordCase=empty-password [ID-LOGIN-0076] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=SQL-like identifier; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=SQL-like identifier; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=SQL-like identifier; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=SQL-like identifier; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 77. ID-LOGIN-0077 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=valid-format-password [ID-LOGIN-0077]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 77 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0077 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=valid-format-password [ID-LOGIN-0077] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=Unicode identifier; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=Unicode identifier; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=Unicode identifier; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=Unicode identifier; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 78. ID-LOGIN-0078 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=wrong-password [ID-LOGIN-0078]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 78 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0078 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=wrong-password [ID-LOGIN-0078] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=Unicode identifier; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=Unicode identifier; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=Unicode identifier; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=Unicode identifier; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 79. ID-LOGIN-0079 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=empty-password [ID-LOGIN-0079]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 79 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0079 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=Unicode identifier; passwordCase=empty-password [ID-LOGIN-0079] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=Unicode identifier; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=Unicode identifier; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=Unicode identifier; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=Unicode identifier; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 80. ID-LOGIN-0080 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=valid-format-password [ID-LOGIN-0080]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 80 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0080 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=valid-format-password [ID-LOGIN-0080] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=overlong identifier; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=overlong identifier; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=overlong identifier; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=overlong identifier; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 81. ID-LOGIN-0081 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=wrong-password [ID-LOGIN-0081]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 81 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0081 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=wrong-password [ID-LOGIN-0081] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=overlong identifier; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=overlong identifier; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=overlong identifier; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=overlong identifier; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 82. ID-LOGIN-0082 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=empty-password [ID-LOGIN-0082]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 82 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0082 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=overlong identifier; passwordCase=empty-password [ID-LOGIN-0082] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=overlong identifier; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=overlong identifier; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=overlong identifier; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=overlong identifier; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 83. ID-LOGIN-0083 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=valid-format-password [ID-LOGIN-0083]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 83 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0083 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=valid-format-password [ID-LOGIN-0083] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=trimmed unknown identifier; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=trimmed unknown identifier; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=trimmed unknown identifier; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=trimmed unknown identifier; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 84. ID-LOGIN-0084 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=wrong-password [ID-LOGIN-0084]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 84 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0084 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=wrong-password [ID-LOGIN-0084] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=trimmed unknown identifier; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=trimmed unknown identifier; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=trimmed unknown identifier; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=trimmed unknown identifier; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 85. ID-LOGIN-0085 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=empty-password [ID-LOGIN-0085]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 85 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0085 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=trimmed unknown identifier; passwordCase=empty-password [ID-LOGIN-0085] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=trimmed unknown identifier; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=trimmed unknown identifier; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=trimmed unknown identifier; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=trimmed unknown identifier; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 86. ID-LOGIN-0086 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=valid-format-password [ID-LOGIN-0086]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 86 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0086 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=valid-format-password [ID-LOGIN-0086] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=reserved-looking username; passwordCase=valid-format-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=reserved-looking username; passwordCase=valid-format-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=reserved-looking username; passwordCase=valid-format-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=reserved-looking username; passwordCase=valid-format-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 87. ID-LOGIN-0087 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=wrong-password [ID-LOGIN-0087]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 87 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0087 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=wrong-password [ID-LOGIN-0087] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=reserved-looking username; passwordCase=wrong-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=reserved-looking username; passwordCase=wrong-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=reserved-looking username; passwordCase=wrong-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=reserved-looking username; passwordCase=wrong-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 88. ID-LOGIN-0088 — Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=empty-password [ID-LOGIN-0088]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 88 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0088 |
| 3 | **Tên kiểm thử** | Đăng nhập tài khoản không tồn tại (chống dò tài khoản) [No account matches supplied identifier] — identifierCase=reserved-looking username; passwordCase=empty-password [ID-LOGIN-0088] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login unknown identity' khi 'Account enumeration and identifier robustness' bằng dữ liệu 'identifierCase=reserved-looking username; passwordCase=empty-password'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: No account matches supplied identifier |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=reserved-looking username; passwordCase=empty-password]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: No account matches supplied identifier; case input: identifierCase=reserved-looking username; passwordCase=empty-password; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: Unknown user is 401 with same generic message as wrong password; empty required password is 400; no token and no 500 [Đối chiếu cho biến thể: Account enumeration and identifier robustness: No account matches supplied identifier — identifierCase=reserved-looking username; passwordCase=empty-password] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 89. ID-LOGIN-0089 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier omitted [ID-LOGIN-0089]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 89 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0089 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier omitted [ID-LOGIN-0089] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'identifier omitted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — identifier omitted]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: identifier omitted; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Required; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — identifier omitted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 90. ID-LOGIN-0090 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier whitespace [ID-LOGIN-0090]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 90 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0090 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier whitespace [ID-LOGIN-0090] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'identifier whitespace'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — identifier whitespace]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: identifier whitespace; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Required; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — identifier whitespace] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 91. ID-LOGIN-0091 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password omitted [ID-LOGIN-0091]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 91 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0091 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password omitted [ID-LOGIN-0091] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'password omitted'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — password omitted]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: password omitted; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Required; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — password omitted] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 92. ID-LOGIN-0092 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password empty [ID-LOGIN-0092]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 92 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0092 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password empty [ID-LOGIN-0092] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'password empty'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — password empty]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: password empty; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 Required; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — password empty] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 93. ID-LOGIN-0093 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password whitespace [ID-LOGIN-0093]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 93 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0093 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — password whitespace [ID-LOGIN-0093] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'password whitespace'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — password whitespace]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: password whitespace; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400 or generic invalid; no token; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — password whitespace] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 94. ID-LOGIN-0094 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — null JSON body [ID-LOGIN-0094]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 94 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0094 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — null JSON body [ID-LOGIN-0094] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'null JSON body'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — null JSON body]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: null JSON body; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no exception response with stack; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — null JSON body] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 95. ID-LOGIN-0095 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — malformed JSON [ID-LOGIN-0095]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 95 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0095 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — malformed JSON [ID-LOGIN-0095] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'malformed JSON'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — malformed JSON]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: malformed JSON; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 400. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 400; no DB write; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — malformed JSON] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 96. ID-LOGIN-0096 — Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier SQL injection literal [ID-LOGIN-0096]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 96 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0096 |
| 3 | **Tên kiểm thử** | Kiểm tra dữ liệu đầu vào đăng nhập [Fresh token count snapshot] — identifier SQL injection literal [ID-LOGIN-0096] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login request validation' khi 'Missing, malformed and hostile inputs' bằng dữ liệu 'identifier SQL injection literal'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Fresh token count snapshot |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — identifier SQL injection literal]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Fresh token count snapshot; case input: identifier SQL injection literal; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 401. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 401 generic; query remains parameterized; no refresh token issued [Đối chiếu cho biến thể: Missing, malformed and hostile inputs: Fresh token count snapshot — identifier SQL injection literal] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: LoginRequest; AuthController.Login; AuthService.LoginAsync. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 97. ID-LOGIN-0097 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0097]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 97 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0097 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0097] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTPS; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE; correct credentials; case input: scheme=HTTPS; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTPS; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 98. ID-LOGIN-0098 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0098]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 98 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0098 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0098] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTPS; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE; correct credentials; case input: scheme=HTTPS; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTPS; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 99. ID-LOGIN-0099 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0099]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 99 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0099 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0099] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTP-Testing; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTP-Testing; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 100. ID-LOGIN-0100 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0100]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 100 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0100 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0100] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTP-Testing; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=HTTP-Testing; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 101. ID-LOGIN-0101 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0101]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 101 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0101 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0101] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=trusted-proxy; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=trusted-proxy; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 102. ID-LOGIN-0102 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0102]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 102 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0102 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_ACTIVE] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0102] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_ACTIVE; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=trusted-proxy; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_ACTIVE; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_ACTIVE — scheme=trusted-proxy; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 103. ID-LOGIN-0103 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0103]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 103 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0103 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0103] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTPS; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED; correct credentials; case input: scheme=HTTPS; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTPS; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 104. ID-LOGIN-0104 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0104]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 104 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0104 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0104] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTPS; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED; correct credentials; case input: scheme=HTTPS; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTPS; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 105. ID-LOGIN-0105 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0105]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 105 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0105 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0105] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTP-Testing; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTP-Testing; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 106. ID-LOGIN-0106 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0106]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 106 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0106 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0106] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTP-Testing; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=HTTP-Testing; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 107. ID-LOGIN-0107 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0107]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 107 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0107 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0107] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=trusted-proxy; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=trusted-proxy; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 108. ID-LOGIN-0108 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0108]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 108 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0108 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed MEMBER_EXPIRED] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0108] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed MEMBER_EXPIRED; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=trusted-proxy; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed MEMBER_EXPIRED; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed MEMBER_EXPIRED — scheme=trusted-proxy; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 109. ID-LOGIN-0109 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0109]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 109 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0109 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0109] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTPS; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF; correct credentials; case input: scheme=HTTPS; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTPS; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 110. ID-LOGIN-0110 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0110]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 110 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0110 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0110] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTPS; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF; correct credentials; case input: scheme=HTTPS; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTPS; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 111. ID-LOGIN-0111 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0111]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 111 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0111 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0111] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTP-Testing; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTP-Testing; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 112. ID-LOGIN-0112 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0112]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 112 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0112 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0112] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTP-Testing; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=HTTP-Testing; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 113. ID-LOGIN-0113 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0113]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 113 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0113 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0113] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=trusted-proxy; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=trusted-proxy; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 114. ID-LOGIN-0114 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0114]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 114 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0114 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed CHEF] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0114] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed CHEF; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=trusted-proxy; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed CHEF; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed CHEF — scheme=trusted-proxy; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 115. ID-LOGIN-0115 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0115]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 115 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0115 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTPS; forwardedHeader=no-XFF [ID-LOGIN-0115] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTPS; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN; correct credentials; case input: scheme=HTTPS; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTPS; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 116. ID-LOGIN-0116 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0116]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 116 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0116 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTPS; forwardedHeader=XFF-first-address [ID-LOGIN-0116] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTPS; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTPS; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN; correct credentials; case input: scheme=HTTPS; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTPS; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 117. ID-LOGIN-0117 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0117]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 117 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0117 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTP-Testing; forwardedHeader=no-XFF [ID-LOGIN-0117] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTP-Testing; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTP-Testing; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 118. ID-LOGIN-0118 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0118]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 118 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0118 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=HTTP-Testing; forwardedHeader=XFF-first-address [ID-LOGIN-0118] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=HTTP-Testing; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTP-Testing; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN; correct credentials; case input: scheme=HTTP-Testing; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=false; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=HTTP-Testing; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 119. ID-LOGIN-0119 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0119]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 119 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0119 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=trusted-proxy; forwardedHeader=no-XFF [ID-LOGIN-0119] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=no-XFF'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=trusted-proxy; forwardedHeader=no-XFF]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=no-XFF; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=trusted-proxy; forwardedHeader=no-XFF] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |

### 120. ID-LOGIN-0120 — Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0120]

| # | Phần tử kiểm thử | Nội dung chi tiết |
|---:|---|---|
| 1 | **STT** | 120 |
| 2 | **ID/Mã kiểm thử** | ID-LOGIN-0120 |
| 3 | **Tên kiểm thử** | Thuộc tính Cookie & ghi nhận IP khi đăng nhập [Seed ADMIN] — scheme=trusted-proxy; forwardedHeader=XFF-first-address [ID-LOGIN-0120] |
| 4 | **Mô tả kiểm thử** | Kiểm tra 'Login cookie and client context' khi 'Cookie attributes and IP capture' bằng dữ liệu 'scheme=trusted-proxy; forwardedHeader=XFF-first-address'. Xác nhận phản hồi mong đợi, thay đổi/không thay đổi dữ liệu và side effect đúng với tình huống này. |
| 5 | **Môi trường kiểm thử** | Môi trường QA/test cô lập cho service Identity; database riêng; không dùng provider hoặc credential production; cố định clock nếu case không kiểm tra biên thời gian. Điều kiện ban đầu: Seed ADMIN; correct credentials |
| 6 | **Các bước thực hiện** | 1) Reset database và dependency test; nạp actor/record đúng Môi trường kiểm thử; ghi lại row count và snapshot của record trước thao tác. 2) Tạo token/claims/cookie và trạng thái session đúng case; ghi snapshot user, refresh-token và quyền trước thao tác. 3) Thực hiện chính xác: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData. 4) Ghi status và response body; với worker/consumer ghi exception, retry, ACK hoặc DLQ. 5) Đọc lại các row/record, outbox, cache hoặc external call được nêu trong kết quả mong đợi và so sánh với snapshot ban đầu. 6) Lưu bằng chứng đã che token, password, PAN, CVV và service key. [Thực thi biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=trusted-proxy; forwardedHeader=XFF-first-address]. |
| 7 | **Dữ liệu để kiểm thử** | Fixture values: Seed ADMIN; correct credentials; case input: scheme=trusted-proxy; forwardedHeader=XFF-first-address; request/action: POST /api/auth/login; no bearer; identifier/password and locked/active account state from TestData |
| 8 | **Kết quả mong đợi** | Xác nhận HTTP 200. Đối chiếu JWT claims, cookie/header transport, refresh-token rotation/revocation và khả năng đăng nhập bằng mật khẩu theo tình huống; không chấp nhận token/session cũ ngoài kỳ vọng. Đối chiếu side effect được case nêu; không để lộ token hoặc paid content. Expected theo source/acceptance: 200; HttpOnly; SameSite=Lax; path=/api/auth; Secure=true; IP uses first forwarded value only behind trusted proxy [Đối chiếu cho biến thể: Cookie attributes and IP capture: Seed ADMIN — scheme=trusted-proxy; forwardedHeader=XFF-first-address] |
| 9 | **Kết quả thực tế** |  |
| 10 | **Đánh giá (Pass / Fail / Blocked / Untested)** | Untested |
| 11 | **Mức độ ưu tiên (Critical / Major / Minor)** | Major |
| 12 | **Người thực hiện** |  |
| 13 | **Ngày thực hiện** |  |
| 14 | **Ghi chú** | Traceability: AuthController.SetRefreshTokenCookie; AuthController.GetIpAddress. Chưa chạy; để trống Kết quả thực tế, Người thực hiện và Ngày thực hiện cho đến khi QA chạy case. |
