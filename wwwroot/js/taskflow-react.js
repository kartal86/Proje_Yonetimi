(function () {
  const { createElement: h, useEffect, useMemo, useState } = React;
  const root = document.getElementById("taskflow-root");
  if (!root) return;

  const statusNames = ["Todo", "InProgress", "Review", "Done"];
  const statusText = { Todo: "Yapilacak", InProgress: "Devam Ediyor", Review: "Incelemede", Done: "Tamamlandi" };
  const priorityNames = ["Low", "Medium", "High", "Critical"];
  const priorityText = { Low: "Dusuk", Medium: "Orta", High: "Yuksek", Critical: "Kritik" };
  const notifNames = ["TaskAssigned", "DeadlineApproaching", "TaskCompleted", "Comment"];
  const icons = {
    dashboard: "D", projects: "P", kanban: "K", users: "U", bell: "N", menu: "M",
    calendar: "C", clock: "H", chart: "G", check: "V", alert: "!", plus: "+",
    arrow: ">", target: "T", list: "L", activity: "A"
  };

  function Icon({ name }) {
    return h("span", { className: "fallback-icon", "aria-hidden": "true" }, icons[name] || name.slice(0, 1).toUpperCase());
  }
  function cls(...x) { return x.filter(Boolean).join(" "); }
  function byId(list, id) { return list.find((item) => item.id === id); }
  function initials(user) { return user && user.name ? user.name.slice(0, 1).toUpperCase() : "?"; }
  function dateValue(value) { return new Date(value); }
  function fmtDate(value, long) {
    return dateValue(value).toLocaleDateString("tr-TR", { day: "2-digit", month: "short", year: long ? "numeric" : undefined });
  }
  function fmtDateTime(value) {
    return dateValue(value).toLocaleString("tr-TR", { day: "2-digit", month: "short", hour: "2-digit", minute: "2-digit" });
  }
  function asStatus(value) { return typeof value === "number" ? statusNames[value] : value; }
  function asPriority(value) { return typeof value === "number" ? priorityNames[value] : value; }
  function asNotif(value) { return typeof value === "number" ? notifNames[value] : value; }
  function clamp(n, min, max) { return Math.max(min, Math.min(max, n)); }
  function shade(hex) {
    const clean = String(hex || "#2563eb").replace("#", "");
    const n = parseInt(clean, 16);
    const r = clamp(((n >> 16) & 255) - 42, 0, 255);
    const g = clamp(((n >> 8) & 255) - 28, 0, 255);
    const b = clamp((n & 255) - 14, 0, 255);
    return `rgb(${r}, ${g}, ${b})`;
  }
  function progress(project, tasks) {
    const related = tasks.filter((t) => t.projectId === project.id);
    if (!related.length) return 0;
    return Math.round(related.filter((t) => asStatus(t.status) === "Done").length / related.length * 100);
  }
  function routeFromLocation() {
    const parts = window.location.pathname.split("/").filter(Boolean);
    const params = new URLSearchParams(window.location.search);
    if (!parts.length) return { page: "dashboard", id: null, projectFilter: params.get("projectId") || "" };
    if (parts[0].toLowerCase() === "project" && parts[1] && parts[1].toLowerCase() === "detail") return { page: "project-detail", id: Number(parts[2]), projectFilter: "" };
    if (parts[0].toLowerCase() === "project") return { page: "projects", id: null, projectFilter: "" };
    if (parts[0].toLowerCase() === "kanban") return { page: "kanban", id: null, projectFilter: params.get("projectId") || "" };
    if (parts[0].toLowerCase() === "user") return { page: "profile", id: Number(parts[2]), projectFilter: "" };
    return { page: "dashboard", id: null, projectFilter: "" };
  }
  function urlFor(page, id, filter) {
    if (page === "projects") return "/Project";
    if (page === "project-detail") return `/Project/Detail/${id}`;
    if (page === "kanban") return filter ? `/Kanban?projectId=${filter}` : "/Kanban";
    if (page === "profile") return `/User/Profile/${id}`;
    return "/";
  }

  function Avatar({ user, size }) {
    return h("span", { className: cls("avatar", size), style: { background: user?.avatarColor || "#475467" } }, initials(user));
  }
  function Badge({ children, type }) { return h("span", { className: cls("badge", type) }, children); }
  function Panel({ title, action, children }) {
    return h("section", { className: "panel" },
      title && h("div", { className: "panel-head" }, h("h2", null, title), action),
      h("div", { className: title ? "panel-body" : "" }, children)
    );
  }

  function App() {
    const [data, setData] = useState(null);
    const [route, setRoute] = useState(routeFromLocation());
    const [activeUserId, setActiveUserId] = useState(Number(new URLSearchParams(location.search).get("userId")) || 1);
    const [menuOpen, setMenuOpen] = useState(false);
    const [notifOpen, setNotifOpen] = useState(false);

    useEffect(() => {
      fetch("/api/taskflow").then((r) => r.json()).then((payload) => {
        setData({ ...payload, tasks: payload.tasks.map((t) => ({ ...t, status: asStatus(t.status), priority: asPriority(t.priority) })) });
      });
      const onPop = () => setRoute(routeFromLocation());
      window.addEventListener("popstate", onPop);
      return () => window.removeEventListener("popstate", onPop);
    }, []);

    function navigate(page, id, filter) {
      const next = urlFor(page, id, filter);
      window.history.pushState({}, "", next);
      setRoute(routeFromLocation());
      setMenuOpen(false);
    }
    function setTasks(updater) { setData((old) => ({ ...old, tasks: updater(old.tasks) })); }
    if (!data) return h("div", { className: "loading" }, "TaskFlow yukleniyor...");

    const activeUser = byId(data.users, activeUserId) || data.users[0];
    const title = route.page === "projects" ? "Projeler" :
      route.page === "project-detail" ? byId(data.projects, route.id)?.name || "Proje Detayi" :
      route.page === "kanban" ? "Kanban Panosu" :
      route.page === "profile" ? `${byId(data.users, route.id)?.name || "Profil"} Profili` : "Dashboard";
    const subtitle = route.page === "dashboard" ? "Portfoy, ekip yukleri ve riskler tek ekranda." :
      route.page === "kanban" ? "Gorevleri surukleyip birakabilir, proje bazinda filtreleyebilirsin." :
      route.page === "projects" ? "Aktif islerin kapsam, ekip ve ilerleme ozeti." :
      route.page === "profile" ? "Kisi bazli gorev ve zaman kaydi gorunumu." : "Proje kapsami, takvim ve ekip akisi.";

    return h("div", { className: "app-shell" },
      menuOpen && h("div", { className: "drawer-shade", onClick: () => setMenuOpen(false) }),
      h(Sidebar, { data, activeUser, route, navigate, open: menuOpen }),
      h("main", { className: "main" },
        h("header", { className: "topbar" },
          h("div", { style: { display: "flex", gap: 12, alignItems: "center" } },
            h("button", { className: "icon-btn mobile-menu", onClick: () => setMenuOpen(true), title: "Menu" }, h(Icon, { name: "menu" })),
            h("div", null, h("h1", null, title), h("p", null, subtitle))
          ),
          h("div", { className: "top-actions" },
            h("select", { className: "select", value: activeUser.id, onChange: (e) => setActiveUserId(Number(e.target.value)) },
              data.users.map((u) => h("option", { key: u.id, value: u.id }, u.name))
            ),
            h("div", { style: { position: "relative" } },
              h("button", { className: "icon-btn", onClick: () => setNotifOpen(!notifOpen), title: "Bildirimler" },
                h(Icon, { name: "bell" }),
                data.notifications.filter((n) => n.userId === activeUser.id && !n.isRead).length > 0 &&
                  h("span", { className: "dot" }, data.notifications.filter((n) => n.userId === activeUser.id && !n.isRead).length)
              ),
              notifOpen && h(NotificationMenu, { notifications: data.notifications.filter((n) => n.userId === activeUser.id).slice().sort((a, b) => dateValue(b.date) - dateValue(a.date)) })
            )
          )
        ),
        h("div", { className: "page" },
          route.page === "projects" && h(ProjectsPage, { data, navigate }),
          route.page === "project-detail" && h(ProjectDetail, { data, projectId: route.id, navigate }),
          route.page === "kanban" && h(KanbanPage, { data, setTasks, initialFilter: route.projectFilter, navigate }),
          route.page === "profile" && h(ProfilePage, { data, userId: route.id, navigate }),
          route.page === "dashboard" && h(Dashboard, { data, navigate })
        )
      )
    );
  }

  function Sidebar({ data, activeUser, route, navigate, open }) {
    const item = (page, label, icon, id) => h("button", { className: cls("nav-item", route.page === page && "active"), onClick: () => navigate(page, id) }, h(Icon, { name: icon }), label);
    return h("aside", { className: cls("side", open && "open") },
      h("div", { className: "brand" }, h("div", { className: "brand-mark" }, "T"), h("div", null, h("strong", null, "TaskFlow"), h("span", null, "Project OS"))),
      h("div", { className: "nav-label" }, "Ana Menu"),
      item("dashboard", "Dashboard", "dashboard"),
      item("projects", "Projeler", "projects"),
      item("kanban", "Kanban Panosu", "kanban"),
      h("div", { className: "nav-label" }, "Ekip"),
      data.users.map((u) => h("button", { key: u.id, className: cls("nav-item", route.page === "profile" && route.id === u.id && "active"), onClick: () => navigate("profile", u.id) }, h(Avatar, { user: u, size: "sm" }), u.name)),
      h("div", { className: "side-user" }, h(Avatar, { user: activeUser }), h("div", null, h("strong", { style: { color: "#fff" } }, activeUser.name), h("div", { className: "tiny" }, activeUser.role)))
    );
  }

  function NotificationMenu({ notifications }) {
    return h("div", { className: "notification-menu" },
      h("div", { className: "panel-head" }, h("h2", null, "Bildirimler")),
      notifications.slice(0, 6).map((n) => h("div", { key: n.id, className: cls("notification-item", !n.isRead && "unread") },
        h("span", { className: "badge", style: { background: "#eef2ff", color: "#2563eb" } }, asNotif(n.type) === "DeadlineApproaching" ? "Tarih" : asNotif(n.type) === "TaskCompleted" ? "Bitti" : "Not"),
        h("div", null, h("div", { style: { fontWeight: 700, fontSize: ".86rem" } }, n.message), h("div", { className: "tiny" }, fmtDateTime(n.date)))
      )),
      !notifications.length && h("div", { className: "empty" }, "Bildirim yok.")
    );
  }

  function Dashboard({ data, navigate }) {
    const today = new Date();
    const completed = data.tasks.filter((t) => t.status === "Done").length;
    const inProgress = data.tasks.filter((t) => t.status === "InProgress").length;
    const overdue = data.tasks.filter((t) => dateValue(t.dueDate) < today && t.status !== "Done").length;
    const upcoming = data.tasks.filter((t) => dateValue(t.dueDate) >= today && dateValue(t.dueDate) <= new Date(today.getTime() + 14 * 86400000) && t.status !== "Done").sort((a, b) => dateValue(a.dueDate) - dateValue(b.dueDate));
    const totalHours = data.timeLogs.reduce((sum, x) => sum + x.hours, 0);
    return h("div", { className: "grid" },
      h("section", { className: "hero" },
        h("div", null, h("h2", null, "Projeler, insanlar ve teslim tarihleri ayni ritimde."), h("p", null, "Backend verileri aynen korunuyor; React arayuz ekip kapasitesini, yaklasan riskleri ve proje akislarini daha okunabilir hale getiriyor.")),
        h("div", { className: "hero-stats" },
          h("div", { className: "hero-stat" }, h("span", null, "Aktif Proje"), h("strong", null, data.projects.length)),
          h("div", { className: "hero-stat" }, h("span", null, "Toplam Saat"), h("strong", null, totalHours)),
          h("div", { className: "hero-stat" }, h("span", null, "Tamamlanan"), h("strong", null, completed)),
          h("div", { className: "hero-stat" }, h("span", null, "Riskli Gorev"), h("strong", null, overdue))
        )
      ),
      h("div", { className: "grid metric-grid" },
        h(Metric, { icon: "list", label: "Toplam Gorev", value: data.tasks.length, color: "#dbeafe", ink: "#1d4ed8" }),
        h(Metric, { icon: "check", label: "Tamamlanan", value: completed, color: "#d1fae5", ink: "#047857" }),
        h(Metric, { icon: "activity", label: "Devam Eden", value: inProgress, color: "#ccfbf1", ink: "#0f766e" }),
        h(Metric, { icon: "alert", label: "Geciken", value: overdue, color: "#fee2e2", ink: "#b91c1c" })
      ),
      h("div", { className: "grid two" },
        h(Panel, { title: "Ekip Yuku" }, h(TeamLoad, { data })),
        h(Panel, { title: "Yaklasan Deadline'lar" }, upcoming.length ? upcoming.map((t) => h(Deadline, { key: t.id, task: t, data })) : h("div", { className: "empty" }, "Yaklasan deadline yok."))
      ),
      h("div", { className: "grid two" },
        h(Panel, { title: "Proje Akisi", action: h("button", { className: "btn", onClick: () => navigate("projects") }, "Tumunu Gor", h(Icon, { name: "arrow" })) }, h(ProjectProgressList, { data, navigate })),
        h(Panel, { title: "Son Aktiviteler" }, h(ActivityList, { data }))
      )
    );
  }
  function Metric({ icon, label, value, color, ink }) {
    return h("div", { className: "panel metric" }, h("div", { className: "metric-icon", style: { background: color, color: ink } }, h(Icon, { name: icon })), h("div", null, h("span", null, label), h("strong", { style: { color: ink } }, value)));
  }
  function TeamLoad({ data }) {
    const max = Math.max(...data.users.map((u) => data.tasks.filter((t) => t.assigneeId === u.id).length), 1);
    return h("div", { className: "grid" }, data.users.map((u) => {
      const tasks = data.tasks.filter((t) => t.assigneeId === u.id);
      const done = tasks.filter((t) => t.status === "Done").length;
      return h("div", { key: u.id, className: "person-line" }, h(Avatar, { user: u }), h("div", { className: "grow" }, h("strong", null, u.name), h("div", { className: "progress", style: { marginTop: 7 } }, h("i", { style: { width: `${tasks.length / max * 100}%`, background: u.avatarColor } }))), h("div", { className: "right tiny" }, h("strong", { style: { color: "#111827" } }, `${done}/${tasks.length}`), " gorev"));
    }));
  }
  function Deadline({ task, data }) {
    const project = byId(data.projects, task.projectId);
    const days = Math.ceil((dateValue(task.dueDate) - new Date()) / 86400000);
    return h("div", { className: "deadline" }, h("span", { className: "badge", style: { background: days <= 3 ? "#fee2e2" : "#fff7ed", color: days <= 3 ? "#b91c1c" : "#c2410c" } }, days <= 0 ? "Gecikti" : `${days} gun`), h("div", { className: "grow" }, h("strong", null, task.title), h("div", { className: "tiny" }, project?.name || "")), h("div", { className: "tiny" }, fmtDate(task.dueDate)));
  }
  function ProjectProgressList({ data, navigate }) {
    return h("div", { className: "grid" }, data.projects.map((p) => {
      const pct = progress(p, data.tasks);
      const related = data.tasks.filter((t) => t.projectId === p.id);
      return h("button", { key: p.id, className: "nav-item", style: { color: "#111827", padding: 0, background: "transparent" }, onClick: () => navigate("project-detail", p.id) },
        h("div", { className: "grow" }, h("div", { style: { display: "flex", justifyContent: "space-between", marginBottom: 7 } }, h("strong", null, p.name), h("span", { className: "tiny" }, `${pct}%`)), h("div", { className: "progress" }, h("i", { style: { width: `${pct}%`, background: p.color } })), h("div", { className: "tiny", style: { marginTop: 5 } }, `${related.filter((t) => t.status === "Done").length} / ${related.length} gorev tamamlandi`))
      );
    }));
  }
  function ActivityList({ data }) {
    return h("div", null, data.timeLogs.slice().sort((a, b) => dateValue(b.date) - dateValue(a.date)).slice(0, 8).map((tl) => {
      const user = byId(data.users, tl.userId);
      const task = byId(data.tasks, tl.taskId);
      return h("div", { key: tl.id, className: "activity" }, h(Avatar, { user, size: "sm" }), h("div", { className: "grow" }, h("strong", null, user?.name || "?"), h("div", { className: "muted" }, tl.description), h("div", { className: "tiny" }, `${fmtDate(tl.date, true)} · ${tl.hours} saat · ${task?.title || ""}`)));
    }));
  }

  function ProjectsPage({ data, navigate }) {
    return h("div", { className: "grid" },
      h("div", { className: "grid metric-grid" },
        h(Metric, { icon: "projects", label: "Toplam Proje", value: data.projects.length, color: "#dbeafe", ink: "#1d4ed8" }),
        h(Metric, { icon: "target", label: "Ortalama Ilerleme", value: `${Math.round(data.projects.reduce((s, p) => s + progress(p, data.tasks), 0) / data.projects.length)}%`, color: "#ccfbf1", ink: "#0f766e" }),
        h(Metric, { icon: "users", label: "Ekip Uyesi", value: data.users.length, color: "#ede9fe", ink: "#6d28d9" }),
        h(Metric, { icon: "clock", label: "Saat Kaydi", value: data.timeLogs.reduce((s, x) => s + x.hours, 0), color: "#fef3c7", ink: "#b45309" })
      ),
      h("div", { className: "grid three" }, data.projects.map((p) => h(ProjectCard, { key: p.id, project: p, data, navigate })))
    );
  }
  function ProjectCard({ project, data, navigate }) {
    const pct = progress(project, data.tasks);
    const tasks = data.tasks.filter((t) => t.projectId === project.id);
    const members = data.users.filter((u) => project.teamMemberIds.includes(u.id));
    return h("button", { className: "panel project-card", onClick: () => navigate("project-detail", project.id), style: { textAlign: "left" } },
      h("div", { className: "project-cover", style: { background: `linear-gradient(135deg, ${project.color}, ${shade(project.color)})` } }, h("div", null, h("h3", null, project.name), h("p", null, project.description)), h(Badge, { type: "done" }, project.status)),
      h("div", { className: "project-meta" }, h("div", { className: "progress" }, h("i", { style: { width: `${pct}%`, background: project.color } })), h("div", { style: { display: "flex", justifyContent: "space-between", alignItems: "center" } }, h("div", { className: "avatar-stack" }, members.slice(0, 4).map((u) => h(Avatar, { key: u.id, user: u, size: "sm" }))), h("span", { className: "tiny" }, `${tasks.length} gorev · ${pct}%`)))
    );
  }

  function ProjectDetail({ data, projectId, navigate }) {
    const project = byId(data.projects, projectId);
    if (!project) return h("div", { className: "empty" }, "Proje bulunamadi.");
    const tasks = data.tasks.filter((t) => t.projectId === project.id);
    const logs = data.timeLogs.filter((tl) => tasks.some((t) => t.id === tl.taskId));
    const manager = byId(data.users, project.managerId);
    const pct = progress(project, data.tasks);
    return h("div", { className: "grid" },
      h("section", { className: "hero", style: { background: `linear-gradient(135deg, ${shade(project.color)}, ${project.color})` } },
        h("div", null, h("h2", null, project.name), h("p", null, project.description)),
        h("div", { className: "hero-stats" }, h("div", { className: "hero-stat" }, h("span", null, "Ilerleme"), h("strong", null, `${pct}%`)), h("div", { className: "hero-stat" }, h("span", null, "Toplam Saat"), h("strong", null, logs.reduce((s, x) => s + x.hours, 0))), h("div", { className: "hero-stat" }, h("span", null, "Gorev"), h("strong", null, tasks.length)), h("div", { className: "hero-stat" }, h("span", null, "Yonetici"), h("strong", null, manager?.name || "-")))
      ),
      h(Panel, { title: "Modern Zaman Cizelgesi" }, h(Timeline, { projects: [project], tasks })),
      h("div", { className: "grid two" },
        h(Panel, { title: "Gorevler", action: h("button", { className: "btn primary", onClick: () => navigate("kanban", null, project.id) }, h(Icon, { name: "kanban" }), "Kanban") }, h(TaskTable, { tasks, data })),
        h("div", { className: "grid" },
          h(Panel, { title: "Ekip" }, project.teamMemberIds.map((id) => h(MemberRow, { key: id, user: byId(data.users, id), tasks }))),
          h(Panel, { title: "Zaman Kayitlari" }, logs.slice().sort((a, b) => dateValue(b.date) - dateValue(a.date)).slice(0, 8).map((tl) => h(TimeRow, { key: tl.id, tl, data })))
        )
      )
    );
  }
  function Timeline({ projects, tasks }) {
    const min = Math.min(...projects.map((p) => dateValue(p.startDate).getTime()));
    const max = Math.max(...projects.map((p) => dateValue(p.endDate).getTime()));
    const span = Math.max(max - min, 1);
    return h("div", null,
      h("div", { className: "timeline-scale" }, h("span", null, fmtDate(min, true)), h("span", null, fmtDate(max, true))),
      h("div", { className: "timeline" }, projects.map((p) => {
        const left = (dateValue(p.startDate).getTime() - min) / span * 100;
        const width = (dateValue(p.endDate).getTime() - dateValue(p.startDate).getTime()) / span * 100;
        return h("div", { key: p.id, className: "timeline-row" }, h("div", { className: "timeline-name" }, p.name), h("div", { className: "timeline-track" }, h("i", { className: "timeline-bar", style: { left: `${left}%`, width: `${Math.max(width, 5)}%`, background: p.color } })));
      }))
    );
  }

  function KanbanPage({ data, setTasks, initialFilter, navigate }) {
    const [filter, setFilter] = useState(initialFilter || "");
    const shown = filter ? data.tasks.filter((t) => t.projectId === Number(filter)) : data.tasks;
    function drop(taskId, status) {
      setTasks((tasks) => tasks.map((t) => t.id === Number(taskId) ? { ...t, status } : t));
      fetch("/Kanban/UpdateStatus", { method: "POST", headers: { "Content-Type": "application/x-www-form-urlencoded" }, body: `taskId=${taskId}&status=${status}` });
    }
    return h("div", null,
      h("div", { className: "kanban-tools" },
        h("select", { className: "select", value: filter, onChange: (e) => { setFilter(e.target.value); navigate("kanban", null, e.target.value); } }, h("option", { value: "" }, "Tum Projeler"), data.projects.map((p) => h("option", { key: p.id, value: p.id }, p.name))),
        h("button", { className: "btn", onClick: () => navigate("projects") }, h(Icon, { name: "projects" }), "Projelere Don")
      ),
      h("div", { className: "board" }, statusNames.map((s) => h(KanbanColumn, { key: s, status: s, tasks: shown.filter((t) => t.status === s), data, onDrop: drop })))
    );
  }
  function KanbanColumn({ status, tasks, data, onDrop }) {
    const [over, setOver] = useState(false);
    return h("section", { className: cls("column", over && "over"), onDragOver: (e) => { e.preventDefault(); setOver(true); }, onDragLeave: () => setOver(false), onDrop: (e) => { e.preventDefault(); setOver(false); onDrop(e.dataTransfer.getData("text/plain"), status); } },
      h("div", { className: "column-head" }, h("h3", null, statusText[status]), h(Badge, { type: status.toLowerCase() }, tasks.length)),
      tasks.map((t) => h(TaskCard, { key: t.id, task: t, data }))
    );
  }
  function TaskCard({ task, data }) {
    const assignee = byId(data.users, task.assigneeId);
    const project = byId(data.projects, task.projectId);
    return h("article", { className: "task-card", draggable: true, onDragStart: (e) => { e.dataTransfer.setData("text/plain", task.id); e.currentTarget.classList.add("dragging"); }, onDragEnd: (e) => e.currentTarget.classList.remove("dragging") },
      h("div", { className: "task-tags" }, h(Badge, { type: task.priority.toLowerCase() }, priorityText[task.priority]), project && h("span", { className: "badge", style: { background: "#f2f4f7", color: "#475467" } }, project.name)),
      h("h4", null, task.title),
      h("p", null, task.description),
      h("div", { className: "task-foot" }, h("div", { style: { display: "flex", alignItems: "center", gap: 7 } }, h(Avatar, { user: assignee, size: "sm" }), h("span", { className: "tiny" }, assignee?.name || "")), h("span", { className: "tiny" }, fmtDate(task.dueDate)))
    );
  }

  function ProfilePage({ data, userId, navigate }) {
    const user = byId(data.users, userId);
    if (!user) return h("div", { className: "empty" }, "Kullanici bulunamadi.");
    const tasks = data.tasks.filter((t) => t.assigneeId === user.id);
    const logs = data.timeLogs.filter((tl) => tl.userId === user.id);
    return h("div", { className: "grid" },
      h("section", { className: "panel profile-head" }, h(Avatar, { user, size: "lg" }), h("div", null, h("h2", { style: { margin: 0 } }, user.name), h("div", { className: "muted" }, user.role), h("div", { className: "profile-stats" }, h("div", null, h("strong", null, tasks.length), h("span", { className: "tiny" }, "Toplam Gorev")), h("div", null, h("strong", null, tasks.filter((t) => t.status === "Done").length), h("span", { className: "tiny" }, "Tamamlanan")), h("div", null, h("strong", null, logs.reduce((s, x) => s + x.hours, 0)), h("span", { className: "tiny" }, "Saat"))))),
      h("div", { className: "grid two" }, h(Panel, { title: "Gorevler" }, h(TaskTable, { tasks, data, navigate })), h(Panel, { title: "Zaman Kayitlari" }, logs.slice().sort((a, b) => dateValue(b.date) - dateValue(a.date)).map((tl) => h(TimeRow, { key: tl.id, tl, data }))))
    );
  }
  function TaskTable({ tasks, data }) {
    return h("div", { className: "table-wrap" }, h("table", null,
      h("thead", null, h("tr", null, ["Gorev", "Proje", "Durum", "Oncelik", "Atanan", "Deadline"].map((x) => h("th", { key: x }, x)))),
      h("tbody", null, tasks.slice().sort((a, b) => dateValue(a.dueDate) - dateValue(b.dueDate)).map((t) => {
        const project = byId(data.projects, t.projectId);
        const assignee = byId(data.users, t.assigneeId);
        return h("tr", { key: t.id }, h("td", null, h("strong", null, t.title), h("div", { className: "tiny" }, t.tags.join(", "))), h("td", null, project?.name || ""), h("td", null, h(Badge, { type: t.status.toLowerCase() }, statusText[t.status])), h("td", null, h(Badge, { type: t.priority.toLowerCase() }, priorityText[t.priority])), h("td", null, h(Avatar, { user: assignee, size: "sm" })), h("td", null, fmtDate(t.dueDate)));
      }))
    ));
  }
  function MemberRow({ user, tasks }) {
    const mine = tasks.filter((t) => t.assigneeId === user.id);
    return h("div", { className: "person-line" }, h(Avatar, { user }), h("div", { className: "grow" }, h("strong", null, user.name), h("div", { className: "tiny" }, user.role)), h("div", { className: "right" }, h("strong", null, `${mine.filter((t) => t.status === "Done").length}/${mine.length}`), h("div", { className: "tiny" }, "gorev")));
  }
  function TimeRow({ tl, data }) {
    const task = byId(data.tasks, tl.taskId);
    return h("div", { className: "activity" }, h("span", { className: "badge", style: { background: "#eef2ff", color: "#1d4ed8" } }, `${tl.hours} sa`), h("div", { className: "grow" }, h("strong", null, tl.description), h("div", { className: "tiny" }, `${fmtDate(tl.date, true)} · ${task?.title || ""}`)));
  }

  ReactDOM.createRoot(root).render(h(App));
}());
