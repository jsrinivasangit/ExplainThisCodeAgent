import { useState } from "react";
import "./App.css";

const API_BASE = "http://localhost:5026";

export default function App() {
  const [language, setLanguage] = useState("csharp");
  const [depth, setDepth] = useState("medium");
  const [context, setContext] = useState("");
  const [code, setCode] = useState("public int Add(int a, int b) => a + b;");
  const [result, setResult] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function explain() {
    setError("");
    setResult("");
    setLoading(true);

    try {
      const res = await fetch(`${API_BASE}/api/explain`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ language, depth, context, code }),
      });

      if (!res.ok) {
        const text = await res.text();
        throw new Error(text || `HTTP ${res.status}`);
      }

      const data = await res.json();
      setResult(data.explanationMarkdown || "");
    } catch (e) {
      setError(e?.message || "Unknown error");
    } finally {
      setLoading(false);
    }
  }

  const canExplain = !loading && code.trim().length >= 5;

  return (
    <div className="page">
      <div className="shell">
        <header className="header">
          <h1 className="title">Explain This Code</h1>
          <div className="subtitle">Ollama-backed explanation (Markdown output)</div>
        </header>

        <main className="card">
          <div className="controlsRow" role="group" aria-label="Controls">
            <div className="control">
              <label className="label" htmlFor="language">
                Language
              </label>
              <select
                id="language"
                className="select"
                value={language}
                onChange={(e) => setLanguage(e.target.value)}
              >
                <option value="csharp">C#</option>
                <option value="javascript">JavaScript</option>
                <option value="typescript">TypeScript</option>
                <option value="python">Python</option>
                <option value="java">Java</option>
                <option value="sql">SQL</option>
              </select>
            </div>

            <div className="control">
              <label className="label" htmlFor="depth">
                Depth
              </label>
              <select
                id="depth"
                className="select"
                value={depth}
                onChange={(e) => setDepth(e.target.value)}
              >
                <option value="short">Short</option>
                <option value="medium">Medium</option>
                <option value="deep">Deep</option>
              </select>
            </div>

            <button className="btnPrimary" onClick={explain} disabled={!canExplain}>
              {loading ? "Explaining..." : "Explain"}
            </button>
          </div>

          <div className="grid">
            <section className="panel">
              <div className="panelHeader">
                <div className="panelTitle">Context</div>
                <div className="panelHint">Optional</div>
              </div>
              <input
                className="input"
                value={context}
                onChange={(e) => setContext(e.target.value)}
                placeholder="e.g., runs in Azure Function, needs performance"
              />
            </section>

            <section className="panel">
              <div className="panelHeader">
                <div className="panelTitle">Code</div>
                <div className="panelHint">Paste code to explain</div>
              </div>
              <textarea
                className="textarea"
                value={code}
                onChange={(e) => setCode(e.target.value)}
                rows={14}
                spellCheck={false}
              />
            </section>
          </div>

          {error && (
            <div className="alert alertError" role="alert">
              <div className="alertTitle">Error</div>
              <div className="alertBody">{error}</div>
            </div>
          )}

          {result && (
            <div className="result">
              <div className="resultHeader">
                <h2 className="resultTitle">Explanation (Markdown)</h2>
              </div>
              <pre className="pre">{result}</pre>
            </div>
          )}

          <footer className="footerNote">
            This tool provides AI based suggestions, which may be inaccurate
          </footer>
        </main>
      </div>
    </div>
  );
}
