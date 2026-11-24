---
name: to-spec
description: Turn the current conversation into a spec (PRD) and save it as a local Markdown file — no interview, just synthesis of what's already been discussed. Use when the user says "/to-spec" or wants to turn a grilling session or discussion into a written spec before breaking it into tickets.
license: MIT
metadata:
  source: https://github.com/mattpocock/skills/tree/d574778f94cf620fcc8ce741584093bc650a61d3/skills/to-spec
---

# To Spec

This skill takes the current conversation context and codebase understanding and produces a spec (you may know this document as a PRD). Do NOT interview the user — just synthesize what you already know.

將規格書寫成專案內的 Markdown 檔。使用指定位置或沿用現有規格文件目錄。本案文件入口為 [專案文件索引](../../../Document/README.md)。

## Process

1. 探索 repo 以了解目前程式碼現況（若尚未探索過）。沿用專案既有詞彙，並查閱本次範圍內已確認的架構或業務決策。
2. 描繪你打算在哪些 Seam 測試這個功能。優先使用既有 Seam 勝於新增。盡量選最高層級的 Seam；若必須新增，盡量放在最高的位置。跨程式碼庫的 Seam 數量越少越好，理想是只有一個。與使用者確認這些 Seam 符合預期。
3. 依下方範本撰寫規格，並使用專案的文件命名慣例。

<spec-template>

## Problem Statement

從使用者角度描述面臨的問題。

## Solution

從使用者角度描述解決方案。

## User Stories

一份**長且完整**的編號清單。每則使用者故事格式為：

1. As an `<actor>`, I want a `<feature>`, so that `<benefit>`

這份清單應盡可能涵蓋這個功能的所有面向。

## Implementation Decisions

列出已做出的實作決策，可包含：

- 將建立/修改的模組
- 這些模組將修改的介面
- 開發者提供的技術澄清
- 架構決策
- Schema 變更
- API 合約
- 特定互動細節

**不要**包含具體檔案路徑或程式碼片段，這些很快就會過期。
例外：若某個 Prototype 產生的片段比文字更精準地表達了決策（狀態機、reducer、schema、型別結構），可以內嵌在對應決策裡，並簡短註記它來自 Prototype。只保留決策相關的部分，不是完整的展示程式碼。

## Testing Decisions

列出已做出的測試決策，包含：

- 什麼是好測試的說明（只測外部行為，不測實作細節）
- 哪些模組將被測試
- 專案中類似測試的先例

## Out of Scope

描述這份規格不涵蓋的範圍。

## Further Notes

其他補充說明。

</spec-template>
