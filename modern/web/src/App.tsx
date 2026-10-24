import { useMemo, useState } from "react";
import {
  Activity, ArrowDownRight, ArrowUpRight, Bell, BookOpen, Bus, CalendarDays,
  Check, ChevronDown, CircleDollarSign, ClipboardCheck, GraduationCap, LayoutDashboard,
  LibraryBig, Menu, Search, Settings2, ShieldCheck, Sparkles, Users, Wallet, X
} from "lucide-react";

type Student = { id: string; name: string; grade: string; section: string; status: "Active" | "Pending"; fee: "Paid" | "Due"; initials: string; color: string };
const demoStudents: Student[] = [
  { id: "JX-2026-001", name: "Ayesha Khan", grade: "Grade 8", section: "A", status: "Active", fee: "Paid", initials: "AK", color: "lavender" },
  { id: "JX-2026-002", name: "Muhammad Hamza", grade: "Grade 7", section: "B", status: "Active", fee: "Due", initials: "MH", color: "peach" },
  { id: "JX-2026-003", name: "Fatima Noor", grade: "Grade 9", section: "A", status: "Active", fee: "Paid", initials: "FN", color: "mint" },
  { id: "JX-2026-004", name: "Ali Raza", grade: "Grade 6", section: "C", status: "Pending", fee: "Due", initials: "AR", color: "sky" },
  { id: "JX-2026-005", name: "Zainab Ahmed", grade: "Grade 5", section: "B", status: "Active", fee: "Paid", initials: "ZA", color: "rose" },
];

const activity = [
  { icon: Users, tone: "purple", title: "New student admission", detail: "Ali Raza · Grade 6-C", time: "09:42 AM" },
  { icon: Wallet, tone: "green", title: "Fee payment recorded", detail: "Ayesha Khan · PKR 12,500", time: "09:18 AM" },
  { icon: ClipboardCheck, tone: "blue", title: "Attendance submitted", detail: "Grade 8-A · 32 students", time: "08:55 AM" },
];

const navGroups = [
  { title: "OVERVIEW", items: [{ label: "Dashboard", icon: LayoutDashboard }, { label: "Calendar", icon: CalendarDays }] },
  { title: "SCHOOL MANAGEMENT", items: [{ label: "Students", icon: Users }, { label: "Academics", icon: BookOpen }, { label: "Attendance", icon: ClipboardCheck }, { label: "Staff", icon: GraduationCap }] },
  { title: "OPERATIONS", items: [{ label: "Fees & Finance", icon: CircleDollarSign }, { label: "Transport", icon: Bus }, { label: "Library", icon: LibraryBig }] },
];

export default function App() {
  const [active, setActive] = useState("Dashboard");
  const [search, setSearch] = useState("");
  const [showDemoNote, setShowDemoNote] = useState(true);
  const [mobileNav, setMobileNav] = useState(false);
  const [showAdmission, setShowAdmission] = useState(false);
  const [students, setStudents] = useState(demoStudents);
  const [newName, setNewName] = useState("");
  const [newGrade, setNewGrade] = useState("Grade 6");
  const [notice, setNotice] = useState("");
  const visibleStudents = useMemo(() => students.filter(s => `${s.name} ${s.id} ${s.grade}`.toLowerCase().includes(search.toLowerCase())), [students, search]);

  function addStudent(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!newName.trim()) return;
    const initials = newName.trim().split(/\s+/).slice(0, 2).map(part => part[0]).join("").toUpperCase();
    setStudents(current => [{ id: `JX-DEMO-${String(current.length + 1).padStart(3, "0")}`, name: newName.trim(), grade: newGrade, section: "A", status: "Pending", fee: "Due", initials, color: "sky" }, ...current]);
    setNewName("");
    setShowAdmission(false);
    setActive("Students");
    setNotice("Demo student added successfully. This change is temporary and is not saved to a database.");
  }

  return (
    <div className="app-shell">
      {mobileNav && <button className="mobile-scrim" aria-label="Close navigation" onClick={() => setMobileNav(false)} />}
      <aside className={`sidebar ${mobileNav ? "sidebar-open" : ""}`}>
        <a className="brand" href="#dashboard" onClick={() => setActive("Dashboard")}>
          <span className="brand-mark"><span>J</span></span>
          <span className="brand-copy"><strong>junction<span>.</span></strong><small>LEARNING MANAGEMENT</small></span>
          <button className="close-nav" aria-label="Close menu" onClick={e => { e.preventDefault(); setMobileNav(false); }}><X size={18} /></button>
        </a>
        <div className="school-switcher"><span className="school-avatar">G</span><span className="school-info"><strong>Greenfield Academy</strong><small>Karachi, Pakistan</small></span><ChevronDown size={15} /></div>
        <nav className="navigation">
          {navGroups.map(group => <div className="nav-group" key={group.title}><div className="nav-label">{group.title}</div>{group.items.map(item => <button key={item.label} className={`nav-item ${active === item.label ? "active" : ""}`} onClick={() => { setActive(item.label); setMobileNav(false); setNotice(""); }}><item.icon size={18} strokeWidth={1.8} /><span>{item.label}</span>{item.label === "Students" && <span className="nav-count">{students.length}</span>}</button>)}</div>)}
        </nav>
        <div className="sidebar-spacer" />
        <div className="sidebar-help"><span className="help-spark"><Sparkles size={17} /></span><strong>Getting started</strong><p>Your demo school is ready to explore.</p><button onClick={() => setShowDemoNote(true)}>View demo notes <ArrowUpRight size={14} /></button></div>
        <button className="nav-item settings-item" onClick={() => setNotice("Settings will be enabled when authentication and school configuration are implemented.")}><Settings2 size={18} /><span>Settings</span></button>
        <div className="user-profile"><div className="user-avatar">AD</div><div className="user-meta"><strong>Admin Demo</strong><small>School Administrator</small></div><ChevronDown size={15} /></div>
      </aside>

      <main className="main-panel">
        <header className="topbar">
          <div className="topbar-left"><button className="mobile-menu" aria-label="Open menu" onClick={() => setMobileNav(true)}><Menu size={20} /></button><div className="breadcrumbs">Workspace <span>/</span> <strong>{active}</strong></div></div>
          <div className="top-actions"><label className="global-search"><Search size={16} /><input aria-label="Search students" placeholder="Search students..." value={search} onChange={e => { setSearch(e.target.value); if (e.target.value) setActive("Students"); }} /><kbd>⌘ K</kbd></label><button className="icon-button notification-button" aria-label="Notifications" onClick={() => setNotice("You’re all caught up. These are sample demo notifications.")}><Bell size={18} /><i /></button><div className="top-avatar">AD</div></div>
        </header>
        <div className="page-content">
          {showDemoNote && <div className="demo-banner"><span className="demo-banner-icon"><Sparkles size={17} /></span><div><strong>You’re exploring the Junction LMS demo</strong><span>Sample data only · Changes are temporary · No real school records connected</span></div><button aria-label="Dismiss demo note" onClick={() => setShowDemoNote(false)}><X size={17} /></button></div>}
          {notice && <div className="notice-banner"><Check size={17} /><span>{notice}</span><button aria-label="Dismiss message" onClick={() => setNotice("")}><X size={16} /></button></div>}

          {active === "Students" ? (
            <section className="students-page">
              <div className="page-heading"><div><div className="eyebrow">SCHOOL DIRECTORY</div><h1>Students</h1><p>Manage student records for Greenfield Academy.</p></div><button className="primary-button" onClick={() => setShowAdmission(true)}><Users size={17} /> Add student</button></div>
              <div className="table-card"><div className="table-toolbar"><div><strong>All students</strong><span>{visibleStudents.length} demo records</span></div><label className="table-search"><Search size={16} /><input placeholder="Find a student..." value={search} onChange={e => setSearch(e.target.value)} /></label></div><div className="table-scroll"><table><thead><tr><th>STUDENT</th><th>STUDENT ID</th><th>CLASS</th><th>STATUS</th><th>FEE STATUS</th></tr></thead><tbody>{visibleStudents.map(s => <tr key={s.id}><td><div className="student-cell"><span className={`student-avatar ${s.color}`}>{s.initials}</span><strong>{s.name}</strong></div></td><td className="id-cell">{s.id}</td><td>{s.grade} · {s.section}</td><td><span className={`status-badge ${s.status.toLowerCase()}`}>{s.status}</span></td><td><span className={`fee-badge ${s.fee.toLowerCase()}`}><i />{s.fee}</span></td></tr>)}</tbody></table>{visibleStudents.length === 0 && <div className="empty-state">No demo students match that search.</div>}</div><div className="table-foot">Demo records are stored only in this browser session.</div></div>
            </section>
          ) : active === "Dashboard" ? (
            <>
              <div className="page-heading"><div><div className="eyebrow">SATURDAY, OCTOBER 24, 2026</div><h1>Good morning, Admin <span className="wave">✦</span></h1><p>Here’s what’s happening at your school today.</p></div><button className="primary-button" onClick={() => setShowAdmission(true)}><Users size={17} /> Add student</button></div>
              <section className="stats-grid">
                <article className="stat-card"><div className="stat-top"><span>Total students</span><span className="stat-icon violet"><Users size={18} /></span></div><div className="stat-value">{(students.length + 1246).toLocaleString()}</div><div className="stat-foot positive"><ArrowUpRight size={15} /><strong>8.2%</strong><span>vs last term</span></div><div className="sparkline violet-line"><svg viewBox="0 0 120 35" preserveAspectRatio="none"><path d="M0 29 C12 27 14 19 25 22 S39 29 50 16 S69 21 79 11 S99 16 120 2" /></svg></div></article>
                <article className="stat-card"><div className="stat-top"><span>Attendance today</span><span className="stat-icon green"><ClipboardCheck size={18} /></span></div><div className="stat-value">94.6<span className="stat-unit">%</span></div><div className="stat-foot positive"><ArrowUpRight size={15} /><strong>2.4%</strong><span>vs last week</span></div><div className="mini-progress"><span style={{ width: "94.6%" }} /></div></article>
                <article className="stat-card"><div className="stat-top"><span>Fees collected</span><span className="stat-icon amber"><Wallet size={18} /></span></div><div className="stat-value">PKR 2.84<span className="stat-unit">M</span></div><div className="stat-foot positive"><ArrowUpRight size={15} /><strong>12.8%</strong><span>this month</span></div><div className="mini-bars"><i /><i /><i /><i /><i /><i /><i /><i /><i /><i /><i /><i /></div></article>
                <article className="stat-card"><div className="stat-top"><span>Teaching staff</span><span className="stat-icon blue"><GraduationCap size={18} /></span></div><div className="stat-value">86</div><div className="stat-foot neutral"><span>Across 12 departments</span></div><div className="avatar-stack"><span>SK</span><span>AR</span><span>MN</span><span>+83</span></div></article>
              </section>
              <section className="dashboard-grid">
                <article className="panel attendance-panel"><div className="panel-heading"><div><h2>Attendance overview</h2><p>Daily student attendance across the school</p></div><button className="select-button" onClick={() => setNotice("Showing the current demo week: 19–24 October 2026.")}>This week <ChevronDown size={14} /></button></div><div className="chart-legend"><span><i className="legend-present" />Present</span><span><i className="legend-absent" />Absent</span><span className="chart-total">94.6% avg.</span></div><div className="chart-area"><div className="y-axis"><span>100%</span><span>75%</span><span>50%</span><span>25%</span><span>0%</span></div><div className="chart-main"><div className="chart-grid-lines"><i /><i /><i /><i /><i /></div><div className="bar-chart">{[{d:"Mon",p:89,a:11},{d:"Tue",p:95,a:5},{d:"Wed",p:92,a:8},{d:"Thu",p:97,a:3},{d:"Fri",p:91,a:9},{d:"Sat",p:95,a:5}].map(day=><div className="bar-column" key={day.d}><div className="bar-pair"><span className="bar-present" style={{height:`${day.p}%`}} title={`${day.p}% present`} /><span className="bar-absent" style={{height:`${day.a}%`}} title={`${day.a}% absent`} /></div><span className="bar-label">{day.d}</span></div>)}</div></div></div></article>
                <article className="panel activities-panel"><div className="panel-heading"><div><h2>Recent activity</h2><p>Latest updates from your school</p></div><button className="more-button" onClick={() => setNotice("The activity centre will be connected to live audit events in a later build.")}>View all <ArrowUpRight size={14} /></button></div><div className="activity-list">{activity.map(item=><div className="activity-row" key={item.title}><span className={`activity-icon ${item.tone}`}><item.icon size={17} /></span><div className="activity-copy"><strong>{item.title}</strong><span>{item.detail}</span></div><time>{item.time}</time></div>)}</div><div className="activity-footer"><Activity size={15} /> Live activity feed <span className="demo-live">DEMO</span></div></article>
              </section>
              <section className="panel students-panel"><div className="panel-heading"><div><h2>Recently added students</h2><p>Latest student records in the demo school</p></div><button className="more-button" onClick={() => { setActive("Students"); setSearch(""); }}>View students <ArrowUpRight size={14} /></button></div><div className="table-scroll"><table><thead><tr><th>STUDENT</th><th>STUDENT ID</th><th>CLASS</th><th>STATUS</th><th>FEE STATUS</th></tr></thead><tbody>{students.slice(0,4).map(s=><tr key={s.id}><td><div className="student-cell"><span className={`student-avatar ${s.color}`}>{s.initials}</span><strong>{s.name}</strong></div></td><td className="id-cell">{s.id}</td><td>{s.grade} · {s.section}</td><td><span className={`status-badge ${s.status.toLowerCase()}`}>{s.status}</span></td><td><span className={`fee-badge ${s.fee.toLowerCase()}`}><i />{s.fee}</span></td></tr>)}</tbody></table></div></section>
              <footer className="app-footer"><span>© 2026 Junction LMS</span><span><i /> Powered by <strong>Junction Systems</strong></span><span className="footer-demo">DEMO ENVIRONMENT</span></footer>
            </>
          ) : (
            <section className="coming-page"><span className="coming-icon"><BookOpen size={27} /></span><div className="eyebrow">JUNCTION LMS MODULE</div><h1>{active}</h1><p>This module is part of the Junction LMS rebuild roadmap. We’re validating the legacy workflows before connecting real data.</p><div className="coming-note"><ShieldCheck size={18} /><span><strong>Demo-safe preview</strong><br />No production database or real student records are connected.</span></div><button className="secondary-button" onClick={() => setActive("Dashboard")}>Back to dashboard</button></section>
          )}
        </div>
      </main>
      {showAdmission && <div className="modal-backdrop" role="presentation" onMouseDown={e => { if (e.target === e.currentTarget) setShowAdmission(false); }}><section className="admission-modal" role="dialog" aria-modal="true" aria-labelledby="admission-title"><div className="modal-head"><div><div className="eyebrow">DEMO WORKFLOW</div><h2 id="admission-title">Add a student</h2><p>Create a temporary sample record.</p></div><button className="icon-button" aria-label="Close dialog" onClick={() => setShowAdmission(false)}><X size={18} /></button></div><form onSubmit={addStudent}><label>Student full name<input autoFocus value={newName} onChange={e => setNewName(e.target.value)} placeholder="e.g. Sara Ahmed" required /></label><label>Class<select value={newGrade} onChange={e => setNewGrade(e.target.value)}>{["Nursery","Kindergarten","Grade 1","Grade 2","Grade 3","Grade 4","Grade 5","Grade 6","Grade 7","Grade 8","Grade 9","Grade 10"].map(g=><option key={g}>{g}</option>)}</select></label><div className="modal-disclaimer"><ShieldCheck size={16} /> Demo only — not saved to a database.</div><button className="primary-button modal-submit" type="submit"><Check size={17} /> Add demo student</button></form></section></div>}
    </div>
  );
}
