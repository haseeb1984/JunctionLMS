import { useEffect, useState } from "react";
import { Activity, ArrowUpRight, BookOpen, GraduationCap, ShieldCheck, Users } from "lucide-react";

type HealthResponse = {
  status: string;
  service: string;
};

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5080").replace(/\/$/, "");

export default function App() {
  const [health, setHealth] = useState<"checking" | "online" | "offline">("checking");

  useEffect(() => {
    const controller = new AbortController();

    fetch(`${apiBaseUrl}/health`, { signal: controller.signal })
      .then((response) => {
        if (!response.ok) throw new Error("Health endpoint returned an error.");
        return response.json() as Promise<HealthResponse>;
      })
      .then((data) => setHealth(data.status === "ok" ? "online" : "offline"))
      .catch((error: unknown) => {
        if (error instanceof DOMException && error.name === "AbortError") return;
        setHealth("offline");
      });

    return () => controller.abort();
  }, []);

  return (
    <main className="app-shell">
      <aside className="sidebar">
        <a className="brand" href="/" aria-label="Junction LMS home">
          <span className="brand-mark">J</span>
          <span><strong>Junction</strong><small>LEARNING MANAGEMENT</small></span>
        </a>
        <div className="nav-label">WORKSPACE</div>
        <a className="nav-item active" href="#overview"><Activity size={18} /> Overview</a>
        <a className="nav-item" href="#students"><Users size={18} /> Students <span className="nav-soon">Planned</span></a>
        <a className="nav-item" href="#academics"><BookOpen size={18} /> Academics <span className="nav-soon">Planned</span></a>
        <a className="nav-item" href="#staff"><GraduationCap size={18} /> Staff <span className="nav-soon">Planned</span></a>
        <div className="sidebar-bottom"><ShieldCheck size={17} /><span>Modern rebuild<br /><small>Foundation preview</small></span></div>
      </aside>

      <section className="main-panel" id="overview">
        <header className="topbar">
          <div><span className="eyebrow">JUNCTION SYSTEMS</span><h1>Learning, connected.</h1></div>
          <div className={`health-pill ${health}`}><span className="health-dot" /> API {health}</div>
        </header>

        <section className="welcome-card">
          <div className="welcome-copy">
            <span className="pill">MODERN PLATFORM · FOUNDATION</span>
            <h2>One connected place<br />for school operations.</h2>
            <p>A fresh, responsive foundation for the next generation of Junction LMS. Core modules will be added after legacy workflows and data rules are verified.</p>
            <a className="text-link" href="https://juncsys.com" target="_blank" rel="noreferrer">Powered by Junction Systems <ArrowUpRight size={16} /></a>
          </div>
          <div className="welcome-art" aria-hidden="true"><div className="orbit orbit-one" /><div className="orbit orbit-two" /><div className="art-core"><GraduationCap size={48} strokeWidth={1.4} /></div><span className="art-node node-one"><Users size={19} /></span><span className="art-node node-two"><BookOpen size={19} /></span><span className="art-node node-three"><Activity size={19} /></span></div>
        </section>

        <div className="section-heading"><div><span className="eyebrow">BUILD ROADMAP</span><h2>Foundation first</h2></div><span className="section-note">No production data connected</span></div>
        <div className="feature-grid">
          <article className="feature-card"><span className="feature-icon indigo"><ShieldCheck size={20} /></span><span className="feature-status">IN PROGRESS</span><h3>Secure foundation</h3><p>Configuration, identity strategy and server-side permissions.</p></article>
          <article className="feature-card"><span className="feature-icon blue"><Users size={20} /></span><span className="feature-status planned">PLANNED</span><h3>People & schools</h3><p>School setup, staff, students and guardian relationships.</p></article>
          <article className="feature-card"><span className="feature-icon teal"><BookOpen size={20} /></span><span className="feature-status planned">PLANNED</span><h3>Academic workflows</h3><p>Classes, sections, attendance, assessments and results.</p></article>
        </div>
        <footer>Junction LMS <span>•</span> Powered by Junction Systems <span className="footer-right">Rebuild scaffold · Not production software</span></footer>
      </section>
    </main>
  );
}
