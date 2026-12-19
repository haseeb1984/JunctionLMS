import { useCallback, useEffect, useState, useRef, type FormEvent } from "react";
import {
  ArrowUpRight, Bell, BookOpen, Bus, CalendarDays, Check,
  ChevronDown, CircleDollarSign, ClipboardCheck, GraduationCap,
  LayoutDashboard, LibraryBig, Menu, Search, Settings2, ShieldCheck,
  Sparkles, Users, Wallet, X
} from "lucide-react";

type StudentStatus = 1 | 2 | 3 | 4;
type AuthSession = { userId: string; email: string | null; userName: string | null; roles: string[] };
type Student = {
  id: string;
  admissionNumber: string;
  firstName: string;
  lastName: string;
  fullName: string;
  dateOfBirth: string;
  guardianName: string | null;
  guardianPhone: string | null;
  status: StudentStatus;
  createdAtUtc: string;
  revision: number;
};
type StudentPage = { items: Student[]; page: number; pageSize: number; totalCount: number };
type StudentForm = {
  admissionNumber: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  guardianName: string;
  guardianPhone: string;
};
const emptyForm: StudentForm = {
  admissionNumber: "", firstName: "", lastName: "", dateOfBirth: "",
  guardianName: "", guardianPhone: ""
};
const statusLabels: Record<StudentStatus, string> = {
  1: "Applicant", 2: "Active", 3: "Withdrawn", 4: "Graduated"
};
const activity = [
  { icon: Users, tone: "purple", title: "Student admissions", detail: "Live student records appear in the Students module", time: "LIVE" },
  { icon: Wallet, tone: "green", title: "Fee collection", detail: "Finance module is not connected yet", time: "—" },
  { icon: ClipboardCheck, tone: "blue", title: "Attendance", detail: "Attendance module is not connected yet", time: "—" },
];
const navGroups = [
  { title: "OVERVIEW", items: [{ label: "Dashboard", icon: LayoutDashboard }, { label: "Calendar", icon: CalendarDays }] },
  { title: "SCHOOL MANAGEMENT", items: [{ label: "Students", icon: Users }, { label: "Academics", icon: BookOpen }, { label: "Attendance", icon: ClipboardCheck }, { label: "Staff", icon: GraduationCap }] },
  { title: "OPERATIONS", items: [{ label: "Fees & Finance", icon: CircleDollarSign }, { label: "Transport", icon: Bus }, { label: "Library", icon: LibraryBig }] },
];

async function readError(response: Response): Promise<string> {
  let body: { detail?: string; title?: string; error?: string } = {};
  try {
    body = await response.json() as { detail?: string; title?: string; error?: string };
  } catch {
    // Use the status-specific fallback when the response has no JSON body.
  }
  if (response.status === 401) return "Your session has ended. Sign in again to continue.";
  if (response.status === 403) return "Access denied. Confirm your school membership and Students module entitlement.";
  if (response.status === 409) {
    if (body.error === "admission_number_in_use") return "That admission number is already assigned to another student.";
    if (body.error === "student_changed_reload_and_retry") return "This student record changed in another request. Reload the latest record before retrying.";
    return body.detail || body.title || "The request conflicts with the current student data. Refresh and try again.";
  }
  if (response.status === 503) return body.detail || body.title || "Required application storage is not configured yet.";
  return body.detail || body.title || body.error || `Request failed (${response.status}).`;
}

async function getAntiforgeryToken(path = "/security/antiforgery-token"): Promise<string> {
  const response = await fetch(path, {
    method: "GET", credentials: "same-origin", cache: "no-store"
  });
  if (!response.ok) throw new Error(await readError(response));
  const body = await response.json() as { requestToken?: string };
  if (!body.requestToken) throw new Error("The server did not issue a request verification token.");
  return body.requestToken;
}

export default function App() {
  const [authSession, setAuthSession] = useState<AuthSession | null>(null);
  const [authLoading, setAuthLoading] = useState(true);
  const [authMode, setAuthMode] = useState<"login" | "bootstrap">("login");
  const [authEmail, setAuthEmail] = useState("");
  const [authPassword, setAuthPassword] = useState("");
  const [bootstrapToken, setBootstrapToken] = useState("");
  const [authSubmitting, setAuthSubmitting] = useState(false);
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmNewPassword, setConfirmNewPassword] = useState("");
  const [passwordSaving, setPasswordSaving] = useState(false);
  const [active, setActive] = useState("Dashboard");
  const [search, setSearch] = useState("");
  const [mobileNav, setMobileNav] = useState(false);
  const [showAdmission, setShowAdmission] = useState(false);
  const [editingStudent, setEditingStudent] = useState<Student | null>(null);
  const [viewingStudent, setViewingStudent] = useState<Student | null>(null);
  const [pendingStatusChange, setPendingStatusChange] = useState<{ student: Student; nextStatus: StudentStatus } | null>(null);
  const [statusChanging, setStatusChanging] = useState(false);
  const [detailsLoading, setDetailsLoading] = useState(false);
  const [students, setStudents] = useState<Student[]>([]);
  const [studentPage, setStudentPage] = useState(1);
  const [studentPageSize, setStudentPageSize] = useState(25);
  const [statusFilter, setStatusFilter] = useState("all");
  const [studentTotal, setStudentTotal] = useState(0);
  const [form, setForm] = useState<StudentForm>(emptyForm);
  const [notice, setNotice] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const studentLoadSequence = useRef(0);
  const studentLoadController = useRef<AbortController | null>(null);

  useEffect(() => {
    let mounted = true;
    async function loadAuthentication() {
      try {
        const sessionResponse = await fetch("/auth/session", {
          credentials: "same-origin", headers: { Accept: "application/json" }, cache: "no-store"
        });
        if (sessionResponse.ok) {
          const session = await sessionResponse.json() as AuthSession;
          if (mounted) setAuthSession(session);
        } else if (sessionResponse.status === 401) {
          const bootstrapResponse = await fetch("/auth/bootstrap-status", {
            credentials: "same-origin", headers: { Accept: "application/json" }, cache: "no-store"
          });
          if (bootstrapResponse.ok) {
            const status = await bootstrapResponse.json() as { canBootstrap?: boolean };
            if (mounted) setAuthMode(status.canBootstrap ? "bootstrap" : "login");
          }
        } else {
          throw new Error(await readError(sessionResponse));
        }
      } catch (cause) {
        if (mounted) setError(cause instanceof Error ? cause.message : "Authentication status could not be loaded.");
      } finally {
        if (mounted) setAuthLoading(false);
      }
    }
    void loadAuthentication();
    return () => { mounted = false; };
  }, []);

  async function submitAuthentication(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (authSubmitting) return;
    setAuthSubmitting(true);
    setError("");
    setNotice("");
    try {
      const token = await getAntiforgeryToken("/security/pre-auth/antiforgery-token");
      const response = await fetch(authMode === "bootstrap" ? "/auth/bootstrap" : "/auth/login", {
        method: "POST",
        credentials: "same-origin",
        headers: { "Content-Type": "application/json", "X-CSRF-TOKEN": token, Accept: "application/json" },
        body: JSON.stringify(authMode === "bootstrap"
          ? { bootstrapToken, email: authEmail.trim(), password: authPassword }
          : { email: authEmail.trim(), password: authPassword })
      });
      if (!response.ok) throw new Error(await readError(response));
      if (authMode === "bootstrap") {
        setAuthMode("login");
        setBootstrapToken("");
        setAuthPassword("");
        setNotice("The first platform administrator has been created. Sign in to continue.");
        return;
      }
      const sessionResponse = await fetch("/auth/session", {
        credentials: "same-origin", headers: { Accept: "application/json" }, cache: "no-store"
      });
      if (!sessionResponse.ok) throw new Error("Sign-in succeeded but the current session could not be loaded.");
      setAuthSession(await sessionResponse.json() as AuthSession);
      setAuthPassword("");
      setNotice("Signed in successfully.");
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "Sign-in could not be completed.");
    } finally {
      setAuthSubmitting(false);
    }
  }

  async function signOut() {
    setError("");
    try {
      const token = await getAntiforgeryToken();
      const response = await fetch("/auth/logout", {
        method: "POST", credentials: "same-origin",
        headers: { "X-CSRF-TOKEN": token, Accept: "application/json" }
      });
      if (!response.ok) throw new Error(await readError(response));
      setAuthSession(null);
      setAuthMode("login");
      setActive("Dashboard");
      setNotice("You have signed out.");
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "Sign-out could not be completed.");
    }
  }

  async function changePassword(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (passwordSaving) return;
    setError("");
    setNotice("");
    if (newPassword !== confirmNewPassword) {
      setError("The new password and confirmation do not match.");
      return;
    }
    if (newPassword.length < 12 || newPassword.length > 1024) {
      setError("The new password must be at least 12 characters long.");
      return;
    }
    setPasswordSaving(true);
    try {
      const token = await getAntiforgeryToken();
      const response = await fetch("/auth/change-password", {
        method: "POST",
        credentials: "same-origin",
        headers: { "Content-Type": "application/json", "X-CSRF-TOKEN": token, Accept: "application/json" },
        body: JSON.stringify({ currentPassword, newPassword })
      });
      if (!response.ok) throw new Error(await readError(response));
      setCurrentPassword("");
      setNewPassword("");
      setConfirmNewPassword("");
      setNotice("Your password has been changed successfully.");
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "Password could not be changed.");
    } finally {
      setPasswordSaving(false);
    }
  }

  const loadStudents = useCallback(async () => {
    const requestSequence = ++studentLoadSequence.current;
    studentLoadController.current?.abort();
    const controller = new AbortController();
    studentLoadController.current = controller;
    setLoading(true);
    setError("");
    try {
      const query = new URLSearchParams({ page: String(studentPage), pageSize: String(studentPageSize) });
      if (search.trim()) query.set("search", search.trim());
      if (statusFilter !== "all") query.set("status", statusFilter);
      const response = await fetch(`/api/students?${query.toString()}`, {
        credentials: "same-origin", headers: { Accept: "application/json" }, signal: controller.signal
      });
      if (!response.ok) throw new Error(await readError(response));
      const result = await response.json() as StudentPage;
      if (requestSequence !== studentLoadSequence.current) return;
      const totalCount = Math.max(0, result.totalCount ?? 0);
      const lastPage = Math.max(1, Math.ceil(totalCount / studentPageSize));
      if (studentPage > lastPage) {
        setStudentPage(lastPage);
        return;
      }
      setStudents(result.items ?? []);
      setStudentTotal(totalCount);
    } catch (cause) {
      if (controller.signal.aborted || requestSequence !== studentLoadSequence.current) return;
      setStudents([]);
      setStudentTotal(0);
      setError(cause instanceof Error ? cause.message : "Could not load student records.");
    } finally {
      if (requestSequence === studentLoadSequence.current) setLoading(false);
    }
  }, [search, studentPage, studentPageSize, statusFilter]);

  useEffect(() => {
    if (active !== "Students") return;
    void loadStudents();
    return () => studentLoadController.current?.abort();
  }, [active, loadStudents]);

  async function addStudent(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSaving(true);
    setError("");
    setNotice("");
    try {
      const token = await getAntiforgeryToken();
      const response = await fetch(editingStudent ? `/api/students/${editingStudent.id}` : "/api/students", {
        method: editingStudent ? "PUT" : "POST",
        credentials: "same-origin",
        headers: { "Content-Type": "application/json", "X-CSRF-TOKEN": token, Accept: "application/json" },
        body: JSON.stringify({
          ...(editingStudent ? {} : { admissionNumber: form.admissionNumber.trim() }),
          firstName: form.firstName.trim(),
          lastName: form.lastName.trim(),
          dateOfBirth: form.dateOfBirth,
          guardianName: form.guardianName.trim() || null,
          guardianPhone: form.guardianPhone.trim() || null,
          ...(editingStudent ? { expectedRevision: editingStudent.revision } : {})
        })
      });
      if (response.status === 409 && editingStudent) {
        const latestResponse = await fetch(`/api/students/${editingStudent.id}`, {
          credentials: "same-origin", headers: { Accept: "application/json" }
        });
        if (latestResponse.ok) {
          const latest = await latestResponse.json() as Student;
          setEditingStudent(latest);
          setForm({
            admissionNumber: latest.admissionNumber,
            firstName: latest.firstName,
            lastName: latest.lastName,
            dateOfBirth: latest.dateOfBirth.slice(0, 10),
            guardianName: latest.guardianName ?? "",
            guardianPhone: latest.guardianPhone ?? ""
          });
          setError("This record changed elsewhere. The latest saved version has been loaded; review it and reapply your edits if needed.");
          return;
        }
        throw new Error("This record changed elsewhere and the latest version could not be loaded. Close the editor and refresh the directory.");
      }
      if (!response.ok) throw new Error(await readError(response));
      setForm(emptyForm);
      setShowAdmission(false);
      setEditingStudent(null);
      setActive("Students");
      setNotice(editingStudent ? "Student details updated successfully." : "Student record created successfully.");
      await loadStudents();
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "Student record could not be created.");
    } finally {
      setSaving(false);
    }
  }

  async function changeStudentStatus(student: Student, nextStatus: StudentStatus): Promise<boolean> {
    const allowedTransition =
      (student.status === 1 && (nextStatus === 2 || nextStatus === 3)) ||
      (student.status === 2 && (nextStatus === 3 || nextStatus === 4));
    if (!allowedTransition) return false;
    setError("");
    setNotice("");
    try {
      const token = await getAntiforgeryToken();
      const response = await fetch(`/api/students/${student.id}/status`, {
        method: "PATCH", credentials: "same-origin",
        headers: { "Content-Type": "application/json", "X-CSRF-TOKEN": token, Accept: "application/json" },
        body: JSON.stringify({ status: nextStatus, expectedRevision: student.revision })
      });
      if (response.status === 409) {
        await loadStudents();
        setError("This student changed elsewhere. The directory has been refreshed; review the current status before trying again.");
        return false;
      }
      if (!response.ok) throw new Error(await readError(response));
      setNotice(`Student status changed to ${statusLabels[nextStatus]}.`);
      await loadStudents();
      return true;
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "Student status could not be changed.");
      return false;
    } finally {
      setStatusChanging(false);
    }
  }

  async function confirmStudentStatusChange() {
    if (!pendingStatusChange || statusChanging) return;
    const { student, nextStatus } = pendingStatusChange;
    setStatusChanging(true);
    if (await changeStudentStatus(student, nextStatus)) setPendingStatusChange(null);
  }

  async function viewStudent(student: Student) {
    setViewingStudent(null);
    setDetailsLoading(true);
    setError("");
    try {
      const response = await fetch(`/api/students/${student.id}`, {
        credentials: "same-origin", headers: { Accept: "application/json" }
      });
      if (!response.ok) throw new Error(await readError(response));
      setViewingStudent(await response.json() as Student);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : "Student details could not be loaded.");
    } finally {
      setDetailsLoading(false);
    }
  }

  function openStudentEditor(student: Student) {
    setEditingStudent(student);
    setForm({
      admissionNumber: student.admissionNumber,
      firstName: student.firstName,
      lastName: student.lastName,
      dateOfBirth: student.dateOfBirth.slice(0, 10),
      guardianName: student.guardianName ?? "",
      guardianPhone: student.guardianPhone ?? ""
    });
    setError("");
    setShowAdmission(true);
  }

  if (authLoading) {
    return <main className="auth-screen"><section className="auth-card"><div className="brand-mark"><span>J</span></div><h1>Junction LMS</h1><p>Checking your secure session…</p></section></main>;
  }

  if (!authSession) {
    return (
      <main className="auth-screen">
        <section className="auth-card">
          <div className="brand-mark"><span>J</span></div>
          <div className="eyebrow">JUNCTION LMS</div>
          <h1>{authMode === "bootstrap" ? "Set up your platform" : "Welcome back"}</h1>
          <p>{authMode === "bootstrap" ? "Create the first Platform Super Admin account to initialize this installation." : "Sign in with your Junction LMS administrator account."}</p>
          {notice && <div className="auth-notice" role="status">{notice}</div>}
          {error && <div className="auth-error" role="alert">{error}</div>}
          <form onSubmit={submitAuthentication}>
            {authMode === "bootstrap" && <label>One-time bootstrap secret<input type="password" autoComplete="off" value={bootstrapToken} onChange={event => setBootstrapToken(event.target.value)} required minLength={32} /></label>}
            <label>Email address<input type="email" autoComplete="username" value={authEmail} onChange={event => setAuthEmail(event.target.value)} required maxLength={256} /></label>
            <label>Password<input type="password" autoComplete={authMode === "bootstrap" ? "new-password" : "current-password"} value={authPassword} onChange={event => setAuthPassword(event.target.value)} required minLength={authMode === "bootstrap" ? 12 : 1} /></label>
            <button className="primary-button auth-submit" type="submit" disabled={authSubmitting}>{authSubmitting ? "Please wait…" : authMode === "bootstrap" ? "Create platform administrator" : "Sign in"}</button>
          </form>
          {authMode === "bootstrap" && <p className="auth-footnote">This first-run setup is available only until the first Identity account is created. Keep the bootstrap secret private.</p>}
        </section>
      </main>
    );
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
        <div className="school-switcher"><span className="school-avatar">J</span><span className="school-info"><strong>Junction LMS</strong><small>School workspace</small></span><ChevronDown size={15} /></div>
        <nav className="navigation">
          {navGroups.map(group => <div className="nav-group" key={group.title}><div className="nav-label">{group.title}</div>{group.items.map(item => <button key={item.label} className={`nav-item ${active === item.label ? "active" : ""}`} onClick={() => { setActive(item.label); setMobileNav(false); setNotice(""); setError(""); }}><item.icon size={18} strokeWidth={1.8} /><span>{item.label}</span>{item.label === "Students" && <span className="nav-count">{students.length}</span>}</button>)}</div>)}
        </nav>
        <div className="sidebar-spacer" />
        <div className="sidebar-help"><span className="help-spark"><Sparkles size={17} /></span><strong>Product status</strong><p>Student records and secure account sign-in are connected; remaining school modules are under development.</p><button onClick={() => setNotice("Student records use protected /api/students endpoints. Account access is provided by ASP.NET Core Identity and secure HttpOnly cookies.")}>View integration status <ArrowUpRight size={14} /></button></div>
        <button className={`nav-item settings-item ${active === "Account" ? "active" : ""}`} onClick={() => { setActive("Account"); setMobileNav(false); setError(""); setNotice(""); }}><Settings2 size={18} /><span>Account</span></button>
        <div className="user-profile"><div className="user-avatar">{(authSession.email ?? "A").slice(0, 1).toUpperCase()}</div><div className="user-meta"><strong>{authSession.email ?? authSession.userName ?? "Signed in"}</strong><small>{authSession.roles.includes("PlatformSuperAdmin") ? "Platform Super Admin" : "Signed in"}</small></div><button type="button" className="secondary-button" onClick={() => void signOut()}>Sign out</button></div>
      </aside>

      <main className="main-panel">
        <header className="topbar">
          <div className="topbar-left"><button className="mobile-menu" aria-label="Open menu" onClick={() => setMobileNav(true)}><Menu size={20} /></button><div className="breadcrumbs">Workspace <span>/</span> <strong>{active}</strong></div></div>
          <div className="top-actions"><label className="global-search"><Search size={16} /><input aria-label="Search students" placeholder="Search students..." value={search} onChange={e => { setSearch(e.target.value); setStudentPage(1); if (e.target.value) setActive("Students"); }} /><kbd>⌘ K</kbd></label><button className="icon-button notification-button" aria-label="Notifications" onClick={() => setNotice("Notifications will be connected to live school events.")}><Bell size={18} /></button><div className="top-avatar">?</div></div>
        </header>
        <div className="page-content">
          {notice && <div className="notice-banner"><Check size={17} /><span>{notice}</span><button aria-label="Dismiss message" onClick={() => setNotice("")}><X size={16} /></button></div>}
          {error && <div className="notice-banner" role="alert"><ShieldCheck size={17} /><span>{error}</span><button aria-label="Dismiss error" onClick={() => setError("")}><X size={16} /></button></div>}

          {active === "Account" ? (
            <section className="account-page">
              <div className="page-heading"><div><div className="eyebrow">SECURITY</div><h1>Account settings</h1><p>Manage your signed-in account credentials.</p></div></div>
              <section className="panel account-password-panel">
                <div className="panel-heading"><div><h2>Change password</h2><p>Confirm your current password before choosing a new one.</p></div><span className="status-badge active">PROTECTED</span></div>
                <form className="account-password-form" onSubmit={changePassword}>
                  <label>Current password<input type="password" autoComplete="current-password" value={currentPassword} onChange={event => setCurrentPassword(event.target.value)} required maxLength={1024} /></label>
                  <label>New password<input type="password" autoComplete="new-password" value={newPassword} onChange={event => setNewPassword(event.target.value)} required minLength={12} maxLength={1024} /></label>
                  <label>Confirm new password<input type="password" autoComplete="new-password" value={confirmNewPassword} onChange={event => setConfirmNewPassword(event.target.value)} required minLength={12} maxLength={1024} /></label>
                  <p className="account-password-hint">Use at least 12 characters, including uppercase and lowercase letters, a number and a symbol.</p>
                  <div><button className="primary-button" type="submit" disabled={passwordSaving}>{passwordSaving ? "Updating password…" : "Update password"}</button></div>
                </form>
              </section>
            </section>
          ) : active === "Students" ? (
            <section className="students-page">
              <div className="page-heading"><div><div className="eyebrow">SCHOOL DIRECTORY</div><h1>Students</h1><p>Student records from the protected school API.</p></div><button className="primary-button" onClick={() => { setEditingStudent(null); setForm(emptyForm); setError(""); setShowAdmission(true); }}><Users size={17} /> Add student</button></div>
              <div className="table-card"><div className="table-toolbar"><div><strong>All students</strong><span>{loading ? "Loading records…" : `${studentTotal} matching records`}</span></div><div className="table-actions"><label className="table-search"><Search size={16} /><input placeholder="Find by name or admission number…" value={search} onChange={e => { setSearch(e.target.value); setStudentPage(1); }} /></label><label className="status-filter-label">Status <select aria-label="Filter students by status" value={statusFilter} onChange={e => { setStatusFilter(e.target.value); setStudentPage(1); }}><option value="all">All statuses</option><option value="1">Applicants</option><option value="2">Active</option><option value="3">Withdrawn</option><option value="4">Graduated</option></select></label>{(search.trim() || statusFilter !== "all") && <button type="button" className="secondary-button clear-filters-button" onClick={() => { setSearch(""); setStatusFilter("all"); setStudentPage(1); }}>Clear filters</button>}</div></div>
                <div className="table-scroll"><table><thead><tr><th>STUDENT</th><th>ADMISSION NO.</th><th>DATE OF BIRTH</th><th>STATUS</th><th>ACTIONS</th></tr></thead><tbody>{students.map(student => <tr key={student.id}><td><div className="student-cell"><span className="student-avatar lavender">{student.firstName.slice(0, 1)}{student.lastName.slice(0, 1)}</span><strong>{student.fullName}</strong></div></td><td className="id-cell">{student.admissionNumber}</td><td>{student.dateOfBirth}</td><td><span className={`status-badge ${({ 1: "pending", 2: "active", 3: "withdrawn", 4: "graduated" } as const)[student.status]}`}>{statusLabels[student.status] ?? "Unknown"}</span></td><td><div className="student-actions"><button type="button" className="secondary-button" onClick={() => void viewStudent(student)}>View</button><button type="button" className="secondary-button" onClick={() => openStudentEditor(student)}>Edit</button>{student.status === 1 && <><button type="button" className="secondary-button" onClick={() => setPendingStatusChange({ student, nextStatus: 2 })}>Activate</button><button type="button" className="secondary-button" onClick={() => setPendingStatusChange({ student, nextStatus: 3 })}>Withdraw</button></>}{student.status === 2 && <><button type="button" className="secondary-button" onClick={() => setPendingStatusChange({ student, nextStatus: 4 })}>Graduate</button><button type="button" className="secondary-button" onClick={() => setPendingStatusChange({ student, nextStatus: 3 })}>Withdraw</button></>}</div></td></tr>)}</tbody></table>
                  {!loading && students.length === 0 && <div className="empty-state">{error ? "Student records are unavailable." : "No student records found. Add the first student when your school session is ready."}</div>}
                  {loading && <div className="empty-state">Loading student records…</div>}
                </div><div className="table-foot"><span>Showing {studentTotal === 0 ? 0 : (studentPage - 1) * studentPageSize + 1}–{Math.min(studentPage * studentPageSize, studentTotal)} of {studentTotal} · Tenant and module access are enforced by the server.</span><div className="student-actions"><label className="page-size-label">Rows <select aria-label="Students per page" value={studentPageSize} onChange={e => { setStudentPageSize(Number(e.target.value)); setStudentPage(1); }}><option value={25}>25</option><option value={50}>50</option><option value={100}>100</option></select></label><button type="button" className="secondary-button" disabled={loading || studentPage <= 1} onClick={() => setStudentPage(value => Math.max(1, value - 1))}>Previous</button><span>Page {studentPage} of {Math.max(1, Math.ceil(studentTotal / studentPageSize))}</span><button type="button" className="secondary-button" disabled={loading || studentPage >= Math.ceil(studentTotal / studentPageSize)} onClick={() => setStudentPage(value => value + 1)}>Next</button></div></div></div>
            </section>
          ) : active === "Dashboard" ? (
            <>
              <div className="page-heading"><div><div className="eyebrow">JUNCTION LMS WORKSPACE</div><h1>Welcome to Junction LMS <span className="wave">✦</span></h1><p>Your school management workspace is being built module by module.</p></div><button className="primary-button" onClick={() => { setActive("Students"); setEditingStudent(null); setForm(emptyForm); setShowAdmission(true); }}><Users size={17} /> Add student</button></div>
              <section className="stats-grid">
                <article className="stat-card"><div className="stat-top"><span>Student records</span><span className="stat-icon violet"><Users size={18} /></span></div><div className="stat-value">—</div><div className="stat-foot neutral"><span>Open Students to load live records</span></div></article>
                <article className="stat-card"><div className="stat-top"><span>Attendance</span><span className="stat-icon green"><ClipboardCheck size={18} /></span></div><div className="stat-value">—</div><div className="stat-foot neutral"><span>Module not connected</span></div></article>
                <article className="stat-card"><div className="stat-top"><span>Fee collection</span><span className="stat-icon amber"><Wallet size={18} /></span></div><div className="stat-value">—</div><div className="stat-foot neutral"><span>Module not connected</span></div></article>
                <article className="stat-card"><div className="stat-top"><span>Teaching staff</span><span className="stat-icon blue"><GraduationCap size={18} /></span></div><div className="stat-value">—</div><div className="stat-foot neutral"><span>Module not connected</span></div></article>
              </section>
              <section className="dashboard-grid">
                <article className="panel attendance-panel"><div className="panel-heading"><div><h2>Implementation status</h2><p>Current product integration state</p></div><span className="status-badge pending">IN DEVELOPMENT</span></div><div className="coming-note"><ShieldCheck size={18} /><span><strong>Students API available</strong><br />Tenant and module protections are active. Durable student storage and sign-in screens remain pending.</span></div><button className="secondary-button" onClick={() => setActive("Students")}>Open student directory</button></article>
                <article className="panel activities-panel"><div className="panel-heading"><div><h2>Module roadmap</h2><p>Live product work, not sample activity</p></div></div><div className="activity-list">{activity.map(item=><div className="activity-row" key={item.title}><span className={`activity-icon ${item.tone}`}><item.icon size={17} /></span><div className="activity-copy"><strong>{item.title}</strong><span>{item.detail}</span></div><time>{item.time}</time></div>)}</div></article>
              </section>
              <footer className="app-footer"><span>© 2026 Junction LMS</span><span><i /> Built by <strong>Junction Systems</strong></span><span className="footer-demo">DEVELOPMENT</span></footer>
            </>
          ) : (
            <section className="coming-page"><span className="coming-icon"><BookOpen size={27} /></span><div className="eyebrow">JUNCTION LMS MODULE</div><h1>{active}</h1><p>This module has not been implemented yet. It will be connected only when its workflows, permissions and data storage are ready.</p><div className="coming-note"><ShieldCheck size={18} /><span><strong>Protected development workspace</strong><br />No sample student records are presented as real school data.</span></div><button className="secondary-button" onClick={() => setActive("Dashboard")}>Back to dashboard</button></section>
          )}
        </div>
      </main>
      {pendingStatusChange && <div className="modal-backdrop" role="presentation" onMouseDown={e => { if (e.target === e.currentTarget && !statusChanging) setPendingStatusChange(null); }}><section className="admission-modal status-confirm-modal" role="alertdialog" aria-modal="true" aria-labelledby="status-confirm-title" aria-describedby="status-confirm-description"><div className="modal-head"><div><div className="eyebrow">CONFIRM STUDENT STATUS</div><h2 id="status-confirm-title">{statusLabels[pendingStatusChange.nextStatus]} student?</h2><p id="status-confirm-description">You are changing {pendingStatusChange.student.fullName} from {statusLabels[pendingStatusChange.student.status]} to {statusLabels[pendingStatusChange.nextStatus]}.</p></div><button className="icon-button" aria-label="Cancel status change" disabled={statusChanging} onClick={() => setPendingStatusChange(null)}><X size={18} /></button></div><div className="modal-disclaimer"><ShieldCheck size={16} /> This change is saved to the student record and may be irreversible. Confirm only after checking the student details.</div><div className="student-actions status-confirm-actions"><button type="button" className="secondary-button" disabled={statusChanging} onClick={() => setPendingStatusChange(null)}>Cancel</button><button type="button" className="primary-button" disabled={statusChanging} onClick={() => void confirmStudentStatusChange()}>{statusChanging ? "Updating…" : `Confirm ${statusLabels[pendingStatusChange.nextStatus]}`}</button></div></section></div>}
      {detailsLoading && <div className="modal-backdrop" role="presentation"><section className="admission-modal" role="status" aria-live="polite"><div className="modal-head"><div><div className="eyebrow">STUDENT RECORD</div><h2>Loading student details…</h2><p>Retrieving the latest tenant-scoped record.</p></div></div></section></div>}
      {viewingStudent && <div className="modal-backdrop" role="presentation" onMouseDown={e => { if (e.target === e.currentTarget) setViewingStudent(null); }}><section className="admission-modal" role="dialog" aria-modal="true" aria-labelledby="student-view-title"><div className="modal-head"><div><div className="eyebrow">STUDENT RECORD</div><h2 id="student-view-title">{viewingStudent.fullName}</h2><p>Latest details returned by the protected student API.</p></div><button className="icon-button" aria-label="Close student details" onClick={() => setViewingStudent(null)}><X size={18} /></button></div><dl className="student-detail-list"><div><dt>Admission number</dt><dd>{viewingStudent.admissionNumber}</dd></div><div><dt>Status</dt><dd>{statusLabels[viewingStudent.status] ?? "Unknown"}</dd></div><div><dt>Date of birth</dt><dd>{viewingStudent.dateOfBirth}</dd></div><div><dt>Guardian</dt><dd>{viewingStudent.guardianName || "Not provided"}</dd></div><div><dt>Guardian phone</dt><dd>{viewingStudent.guardianPhone || "Not provided"}</dd></div><div><dt>Created</dt><dd>{new Date(viewingStudent.createdAtUtc).toLocaleString()}</dd></div><div><dt>Record revision</dt><dd>{viewingStudent.revision}</dd></div><div><dt>Student ID</dt><dd>{viewingStudent.id}</dd></div></dl><div className="student-actions"><button type="button" className="secondary-button" onClick={() => { setViewingStudent(null); openStudentEditor(viewingStudent); }}>Edit student</button><button type="button" className="primary-button" onClick={() => setViewingStudent(null)}>Close</button></div></section></div>}
      {showAdmission && <div className="modal-backdrop" role="presentation" onMouseDown={e => { if (e.target === e.currentTarget && !saving) setShowAdmission(false); }}><section className="admission-modal" role="dialog" aria-modal="true" aria-labelledby="admission-title"><div className="modal-head"><div><div className="eyebrow">{editingStudent ? "STUDENT DETAILS" : "STUDENT REGISTRATION"}</div><h2 id="admission-title">{editingStudent ? "Edit student" : "Add a student"}</h2><p>{editingStudent ? "Update this student through the protected API." : "Create a student record through the API."}</p></div><button className="icon-button" aria-label="Close dialog" disabled={saving} onClick={() => { setShowAdmission(false); setEditingStudent(null); setForm(emptyForm); }}><X size={18} /></button></div>
        <form onSubmit={addStudent}>
          {!editingStudent && <label>Admission number<input value={form.admissionNumber} onChange={e => setForm(v => ({ ...v, admissionNumber: e.target.value }))} maxLength={32} required placeholder="e.g. JX-2026-001" /></label>}
          <label>First name<input value={form.firstName} onChange={e => setForm(v => ({ ...v, firstName: e.target.value }))} maxLength={80} required /></label>
          <label>Last name<input value={form.lastName} onChange={e => setForm(v => ({ ...v, lastName: e.target.value }))} maxLength={80} required /></label>
          <label>Date of birth<input type="date" value={form.dateOfBirth} onChange={e => setForm(v => ({ ...v, dateOfBirth: e.target.value }))} max={new Date().toISOString().slice(0, 10)} required /></label>
          <label>Guardian name (optional)<input value={form.guardianName} onChange={e => setForm(v => ({ ...v, guardianName: e.target.value }))} maxLength={120} /></label>
          <label>Guardian phone (optional)<input value={form.guardianPhone} onChange={e => setForm(v => ({ ...v, guardianPhone: e.target.value }))} maxLength={32} /></label>
          <div className="modal-disclaimer"><ShieldCheck size={16} /> Requires a signed-in user, active school membership and enabled Students module.</div>
          <button className="primary-button modal-submit" type="submit" disabled={saving}>{saving ? "Saving…" : <><Check size={17} /> {editingStudent ? "Save changes" : "Create student"}</>}</button>
        </form></section></div>}
    </div>
  );
}
