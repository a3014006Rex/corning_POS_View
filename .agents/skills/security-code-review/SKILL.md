---
name: security-code-review
description: 針對 ASP.NET Core 和網頁前端進行防禦性安全審查，檢查存取控制、注入、CSRF、XSS 與敏感資訊處理，並以繁體中文回報。Use when reviewing web application security or input handling.
license: Proprietary
metadata:
  source: local
---

# 安全性程式碼審查

依實際的身分、資料流與部署邊界檢查下列項目，並沿用專案的安全契約。

| 項目 | 審查重點 |
|---|---|
| 存取控制 | 受保護的端點是否驗證身分，伺服器是否依使用者權限限制資料範圍及物件存取？ |
| 注入 | SQL、命令及其他外部介面是否使用相應的安全 API 或參數化？ |
| CSRF | 使用瀏覽器自動附帶的憑證時，改變狀態的端點是否驗證防偽資訊？核對共用 API client 及繞過該 client 的呼叫。 |
| XSS | 檢查 Vue 的 `v-html`、Razor 的 `@Html.Raw()` 及 JavaScript 的 `innerHTML`。確認資料經過對應情境的編碼，必要的富文字 HTML 經過清理。 |
| 敏感資訊 | 原始碼、設定、回應、頁面及日誌是否暴露金鑰、憑證或個資？ |

使用[報告範本](templates/ReportTemplate.md)，附上程式位置、成立條件、影響及修正方向。依實際影響排序，標明證據及仍待確認的項目。
