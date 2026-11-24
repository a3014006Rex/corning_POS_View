---
name: code-review
description: 對程式異動進行雙軸審查（Standards Review + Spec Review），核對 Git Diff 基準、專案 Style Skill、需求/Issue 完整度、Scope Creep 與 Build/Test 驗證證據。Use when user asks for a code review, says "/review", requests a pull request review, or wants to check standards and spec compliance before merging.
license: MIT
metadata:
  source: https://github.com/mattpocock/skills/tree/d574778f94cf620fcc8ce741584093bc650a61d3/skills/code-review
---

# 🔍 Code Review（雙軸審查）

## 總則

本 Skill 針對「這次異動」進行審查，分成兩個獨立軸線。若目前 Agent 環境不支援 Subagent 並行執行，**必須依序完整執行兩軸**，不可只做其中一軸就視為完成審查。

---

## 1️⃣ 基準線 (Baseline)

- 審查範圍以 `git diff`（相對於目標 branch 或最後一次核准的版本）為準，不審查未變更的既有程式碼。
- 若使用者未指定基準，預設對照 `main`（或當前 repo 的預設分支）。
- 若有原始需求／Issue／PRD，審查前先取得其內容，作為 Spec Review 的比對基準；若找不到，明確向使用者確認需求範圍。

---

## 2️⃣ Standards Review（規範審查）

檢查本次異動是否符合專案既有規範：

- [ ] 是否遵循目前專案的 `AGENTS.md`、對應開發 Skill 與既有契約
- [ ] 命名、分層、共用元件與 API 行為是否符合專案慣例
- [ ] 是否有明顯的安全疑慮（屬安全性質時，另呼叫 `security-code-review`）
- [ ] 是否符合 `karpathy-guidelines`（依需求控制變更範圍，沿用合適的既有實作）

## 3️⃣ Spec Review（規格審查）

檢查本次異動是否「完整且僅」實現原始需求：

- [ ] 對照原始需求／Issue，逐項確認**沒有遺漏**
- [ ] 確認**沒有 Scope Creep**——沒有超出需求範圍的額外功能、重構或改動
- [ ] 若需求描述模糊，確認先前是否已與使用者確認過假設，而非自行假設

## 4️⃣ Build／Test／驗證證據

- [ ] 是否依變更範圍執行專案指定的驗證，並附上指令與結果
- [ ] 若牽涉行為變更或 Bug 修正，是否有對應的測試或手動驗證證據
- [ ] 是否有可驗證的具體證據，而非「應該沒問題」這類未驗證結論

---

## 5️⃣ 輸出格式

依序輸出兩份獨立報告，不要混在一起：

1. **Standards Review 報告**：逐項列出符合／不符合，並附上檔案與行號
2. **Spec Review 報告**：逐項對照需求項目，標示「已完成」「遺漏」「Scope Creep」

最後附上「Build/Test 驗證證據摘要」，說明是否已實際執行、結果為何。

---

## 6️⃣ 執行指引

1. 取得 Git Diff 基準與原始需求／Issue 內容。
2. 依序完成 Standards Review、Spec Review（若環境不支援 Subagent 並行，依序執行，不可省略任一軸）。
3. 檢查 Build／Test 證據，缺少時明確指出並要求補齊，不可略過直接判定通過。
4. 輸出兩份報告 + 驗證證據摘要。
