---
name: ponytail-review
description: >-
  Code review focused exclusively on over-engineering. Finds what to delete — reinvented standard library, unneeded dependencies, speculative abstractions, dead flexibility. One line per finding: location, what to cut, what replaces it. Use when the user says "review for over-engineering", "what can we delete", "is this over-engineered", "simplify review", or invokes /ponytail-review. Complements correctness-focused review, this one only hunts complexity.
license: MIT
metadata:
  source: https://github.com/DietrichGebert/ponytail/tree/main/skills/ponytail-review
---

# ✂️ Ponytail Review（精簡診斷 Diff 審查）

## 總則

只審查這次 Diff 有沒有不必要的複雜度。每個發現一行：位置、要刪什麼、換成什麼。這份 Diff 最好的結果，是變得更短。

**明確不做的事**（必須在報告中聲明，不得讓使用者誤以為已涵蓋）：

- 不做 Code Review（不檢查 Standards／Spec，那是 [`code-review`](../code-review/SKILL.md) 的職責）
- 不做 Security Review（那是 [`security-code-review`](../security-code-review/SKILL.md) 的職責）
- 不做效能審查
- 不是 [`tdd`](../tdd/SKILL.md) 的替代品

若使用者只依賴本 Skill 就認為程式碼「審查完成」，必須提醒仍需視情況執行 `code-review`（與必要時的 `security-code-review`）。

---

## 輸出格式

`L<行號>: <標籤> <發現>。<替代方案>。`；跨檔案時用 `<檔案>:L<行號>: ...`。

標籤：

- `delete:` 死程式碼、沒用到的彈性、推測性功能。替代方案：無。
- `stdlib:` 標準庫已經有的東西卻手刻了一份。指名對應的函式。
- `native:` 平台／框架原生功能已經做到的事，卻引入依賴或額外程式碼。指名對應功能。
- `yagni:` 只有一個實作的抽象、沒人設定過的設定項、只有一個呼叫端的分層。
- `shrink:` 邏輯相同、行數更少。附上精簡後的寫法。

## 範例

❌「這個 EmailValidator 類別可能比需要的還複雜，是否考慮過這些驗證規則現階段是否都必要？」

✅ `L12-38: stdlib: 27 行的驗證器類別。email 含 "@" 一行判斷即可，真正的驗證是確認信。`

✅ `L4: native: 為了一個格式化呼叫引入 moment.js。改用 Intl.DateTimeFormat，0 個依賴。`

✅ `repo.py:L88: yagni: AbstractRepository 只有一個實作。先內聯，等第二個實作出現再抽象。`

✅ `L52-71: delete: 對一個冪等本地呼叫包了重試包裝。沒有東西需要替代。`

✅ `L30-44: shrink: 手寫迴圈組字典。改用 dict(zip(keys, values))，1 行。`

---

## 計分

最後只給一個指標：`net: -<N> 行可省`。

若沒有可刪的，直接說「已經很精簡，可以直接送出。」並停止，不要硬找問題湊字數。

---

## 邊界

範圍只限「過度設計與複雜度」。正確性 Bug、安全漏洞、效能問題明確不在本 Skill 範圍內，交給一般審查流程（`code-review`／`security-code-review`），不要混在這裡判。

單一的 smoke test 或以 `assert` 為基礎的自我檢查，是 [`ponytail`](../ponytail/SKILL.md) 判斷階梯規定的最低限度，不算冗餘，絕不建議刪除。

本 Skill 只列出發現，不自動套用修正。

「stop ponytail-review」或「normal mode」→ 還原為一般（較詳細）的審查風格。
