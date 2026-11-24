---
name: file-upload-security
description: 檔案上傳安全規範。Use when implementing or reviewing upload validation, file storage, or download authorization.
license: Proprietary
metadata:
  source: local
---

# 檔案上傳安全

- 依功能設定請求和單檔大小上限，並限制串流讀取量。
- 用副檔名白名單做初步檢查，再用檔案特徵或格式解析器驗證內容。上傳者提供的 MIME 僅供參考。
- 儲存目錄由伺服器設定，預設使用 Web Root 外的目錄。由伺服器產生檔名並以不覆蓋既有檔案的方式寫入。
- 檢查上傳及下載授權。若使用 Cookie 等由瀏覽器自動附帶的憑證，沿用框架的 CSRF 防護。
- 依用途與部署環境完成掃描後再開放存取。回應和稽核沿用專案的 API 契約與個資規則。

[FileUploadHelper.cs](templates/FileUploadHelper.cs) 示範 ASP.NET Core 的基本上傳資訊驗證。傳入不區分大小寫的副檔名白名單，例如用 `StringComparer.OrdinalIgnoreCase` 建立 `HashSet<string>`，再接上實際的內容驗證與儲存流程。
