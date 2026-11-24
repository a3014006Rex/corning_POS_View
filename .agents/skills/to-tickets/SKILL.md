---
name: to-tickets
description: Break a plan, spec, or conversation into a local Markdown work breakdown with independently verifiable tickets and explicit dependencies. Use when the user says "/to-tickets" or asks for an ordered set of implementation tickets.
license: MIT
metadata:
  source: https://github.com/mattpocock/skills/tree/d574778f94cf620fcc8ce741584093bc650a61d3/skills/to-tickets
---

# To Tickets

將一份計畫、規格（spec）或目前對話拆解成一組 **tickets**——tracer-bullet 式的垂直切片，每張都宣告會卡住它的其他 ticket。

成果寫入專案內的 Markdown 文件。沿用 [專案文件索引](../../../Document/README.md) 中的規劃與工作項目位置，或使用使用者指定的路徑。

## Process

### 1. 蒐集脈絡

從目前對話已有的內容開始。若使用者提供參考資料（spec 路徑、issue 編號或連結）作為輸入，讀取其完整內容。

### 2. 探索程式碼庫（選）

若尚未探索過，先探索以了解目前程式碼現況。Ticket 標題與描述應使用專案 domain glossary 的詞彙，並尊重你正在觸及範圍內既有的 ADR。

尋找是否有機會先「prefactor」程式碼讓實作更容易。「先讓改動變容易，再做容易的改動。」

### 3. 草擬垂直切片

把工作拆成 **tracer bullet** ticket。

<vertical-slice-rules>

- 每個切片都要切出一條窄但**完整**的路徑，貫穿每一層（schema、API、UI、測試）——是垂直切片，不是單一層的水平切片
- 完成的切片本身就可以展示或驗證
- 每個切片的大小要能塞進單一個全新的 context window
- 任何 prefactoring 都應該先做

</vertical-slice-rules>

給每張 ticket 標上 **blocking edges**——必須先完成才能開始這張的其他 ticket。沒有 blocker 的 ticket 可以立刻開始。

**大範圍重構（Wide Refactor）是垂直切片的例外。** Wide refactor 是指單一機械性變更（重新命名欄位、改變共用型別）但**影響範圍（blast radius）** 橫跨整個程式碼庫，一次編輯就會讓數千個呼叫點同時壞掉，沒有任何垂直切片能夠獨立過關的情況。

遇到這種情況不要硬套 tracer bullet，改用 **expand–contract** 排序：先 expand，在舊寫法旁邊加上新寫法，不破壞任何東西；接著依 blast radius（依套件、依目錄）分批把呼叫點遷移過去，每一批都是獨立 ticket、被 expand 卡住，批次之間 CI 保持綠燈（因為舊寫法還在）；最後 contract，在所有遷移批次都完成後，用一張 ticket 刪除舊寫法。若連分批都無法各自保持綠燈，維持這個順序，但讓它們共用一個整合分支，全部卡住最後一張「整合並驗證」的 ticket——green 只在那裡才被承諾。

### 4. 詢問使用者

把提議的拆解以編號清單呈現。每張 ticket 顯示：

- **Title**：簡短描述性名稱
- **Blocked by**：哪些其他 ticket（若有）必須先完成
- **What it delivers**：這張 ticket 讓端到端的哪個行為可以運作

詢問使用者：

- 拆解的粒度是否恰當？（太粗/太細）
- Blocking edges 是否正確——每張 ticket 是否只依賴真正卡住它的 ticket？
- 有沒有 ticket 需要合併或再拆分？

反覆調整直到使用者核准這份拆解。

### 5. 寫入工作項目文件

所有 ticket 依相依順序排列（blocker 在前），每張都用「Blocked by」列出它依賴的 ticket 標題。沿用既有工作項目格式，或使用下方範本。

<tickets-file-template>

# Tickets: `<short name of the work>`

一行摘要說明這些 ticket 要建構什麼。若有來源 spec，附上參考。

處理 **frontier**：任何 blocker 都已完成的 ticket。若是純線性鏈，由上到下即可。

## `<Ticket title>`

**What to build:** 這張 ticket 讓端到端的哪個行為可以運作，從使用者角度描述——不是逐層的實作清單。

**Blocked by:** 卡住這張的 ticket 標題，或「None — can start immediately」。

- [ ] Acceptance criterion 1
- [ ] Acceptance criterion 2

## `<Ticket title>`

...

</tickets-file-template>

兩種範本（spec 與 tickets）都避免寫死具體檔案路徑或程式碼片段——它們很快就會過期。例外：若某個 Prototype 產生的片段比文字更精準地表達了決策（狀態機、reducer、schema、型別結構），可以內嵌並簡短註記它來自 Prototype，只保留決策相關的部分。

一次處理 frontier 上的一張 ticket，搭配 [tdd](../tdd/SKILL.md) 執行，每張 ticket 之間清空 context。
