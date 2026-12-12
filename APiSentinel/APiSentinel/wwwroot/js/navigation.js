/* ==========================================================================
   API Sentinel — Shared Sidebar, Topbar & Cross-Page Navigation
   ========================================================================== */

(function (window, document) {
  'use strict';

  function buildNavItems() {
    return [
      { section: 'Overview' },
      { id: 'dashboard', label: 'Dashboard', icon: 'bi-grid-1x2', href: '/Dashboard/Index' },
      { id: 'projects', label: 'Projects', icon: 'bi-folder2-open', href: '/Projects/Index' },
      { id: 'apis', label: 'APIs', icon: 'bi-diagram-3', href: '/APIs/Index' },

      { section: 'Testing & Specs' },
      { id: 'api-testing', label: 'API Testing', icon: 'bi-terminal', href: '/Testing/Index', pill: 'Workbench' },
      { id: 'test-results', label: 'Test Results', icon: 'bi-clipboard2-check', href: '/Testing/Results' },
      { id: 'test-history', label: 'Test History', icon: 'bi-clock-history', href: '/Testing/History' },
      { id: 'openapi-import', label: 'OpenAPI Import', icon: 'bi-file-earmark-code', href: '/OpenApi/Index' },

      { section: 'Operations' },
      { id: 'monitoring', label: 'Monitoring', icon: 'bi-activity', href: '/Monitoring/Index' },
      { id: 'environments', label: 'Environments', icon: 'bi-sliders', href: '/Environments/Index' },
      { id: 'settings', label: 'Settings', icon: 'bi-gear', href: '/Account/Index' }
    ];
  }

  function renderAppShell() {
    const shell = document.querySelector('[data-app-shell]');
    if (!shell) return;

    const activeNav = document.body.dataset.nav || 'dashboard';
    const pageTitle = document.body.dataset.pageTitle || 'Dashboard';
    const breadcrumb = document.body.dataset.breadcrumb || 'Workspace';

    const store = window.ApiSentinel.getStore();
    const user = store.user;

    const navHtml = buildNavItems().map((item) => {
      if (item.section) {
        return `<div class="sidebar-section-label">${item.section}</div>`;
      }
      const isActive = item.id === activeNav ? 'active' : '';
      const pillHtml = item.pill ? `<span class="sidebar-link-pill">${item.pill}</span>` : '';
      return `
        <a href="${item.href}" class="sidebar-link ${isActive}">
          <i class="bi ${item.icon}"></i>
          <span>${item.label}</span>
          ${pillHtml}
        </a>
      `;
    }).join('');

    const sidebarEl = document.getElementById('appSidebar');
    if (sidebarEl) {
      sidebarEl.innerHTML = `
        <div class="sidebar-brand">
          <a href="/Dashboard/Index" class="sidebar-brand-link">
            <img src="/images/logo.svg" alt="API Sentinel" width="32" height="32">
            <span>API Sentinel</span>
          </a>
          <span class="sidebar-brand-badge">Pro</span>
        </div>
        <nav class="sidebar-nav" aria-label="Main navigation">
          ${navHtml}
        </nav>
        <div class="sidebar-footer">
          <div class="sidebar-user-card">
            <div class="sidebar-user-avatar">${window.ApiSentinel.escapeHtml(user.initials)}</div>
            <div class="sidebar-user-meta">
              <div class="sidebar-user-name">${window.ApiSentinel.escapeHtml(user.name)}</div>
              <div class="sidebar-user-role">${window.ApiSentinel.escapeHtml(user.workspace)}</div>
            </div>
            <a href="/Account/Login" class="text-white-50" title="Sign Out" aria-label="Sign Out">
              <i class="bi bi-box-arrow-right"></i>
            </a>
          </div>
        </div>
      `;
    }

    const unreadCount = store.notifications.filter((n) => n.unread).length;
    const notifItems = store.notifications.map((n) => `
      <div class="px-3 py-2 border-bottom small">
        <div class="fw-medium text-dark">${window.ApiSentinel.escapeHtml(n.title)}</div>
        <div class="text-secondary-as" style="font-size:0.72rem;">${window.ApiSentinel.escapeHtml(n.time)}</div>
      </div>
    `).join('');

    const topbarEl = document.getElementById('appTopbar');
    if (topbarEl) {
      topbarEl.innerHTML = `
        <div class="topbar-left">
          <button type="button" class="btn btn-sm btn-outline-royal d-lg-none" id="mobileMenuToggle" aria-label="Toggle navigation">
            <i class="bi bi-list fs-5"></i>
          </button>
          <div class="topbar-title-group">
            <div class="topbar-breadcrumb">
              <a href="/Dashboard/Index" class="text-secondary-as">API Sentinel</a>
              <i class="bi bi-chevron-right" style="font-size:0.65rem;"></i>
              <span>${window.ApiSentinel.escapeHtml(breadcrumb)}</span>
            </div>
            <h1 class="topbar-page-title">${window.ApiSentinel.escapeHtml(pageTitle)}</h1>
          </div>
        </div>
        <div class="topbar-right">
          <div class="topbar-search">
            <i class="bi bi-search"></i>
            <input type="search" class="form-control" id="globalQuickSearch" placeholder="Search projects, APIs..." autocomplete="off">
            <div class="topbar-search-results" id="globalSearchResults"></div>
          </div>

          <div class="dropdown">
            <button class="topbar-icon-btn" type="button" data-bs-toggle="dropdown" aria-expanded="false" aria-label="Notifications">
              <i class="bi bi-bell"></i>
              ${unreadCount > 0 ? '<span class="topbar-notif-dot"></span>' : ''}
            </button>
            <div class="dropdown-menu dropdown-menu-end p-0 shadow-sm" style="width: 310px;">
              <div class="px-3 py-2 border-bottom d-flex justify-content-between align-items-center">
                <span class="fw-semibold small">Notifications</span>
                <button type="button" class="btn btn-link btn-sm p-0 text-decoration-none small" id="markAllNotifRead">Mark read</button>
              </div>
              <div>${notifItems}</div>
              <div class="p-2 text-center bg-light">
                <a href="/Monitoring/Index" class="small fw-medium">View monitoring alerts</a>
              </div>
            </div>
          </div>

          <div class="dropdown">
            <button class="topbar-avatar-btn dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
              <span class="topbar-avatar-circle">${window.ApiSentinel.escapeHtml(user.initials)}</span>
              <span class="d-none d-md-inline">${window.ApiSentinel.escapeHtml(user.name)}</span>
            </button>
            <ul class="dropdown-menu dropdown-menu-end shadow-sm small">
              <li class="px-3 py-2 border-bottom">
                <div class="fw-semibold">${window.ApiSentinel.escapeHtml(user.name)}</div>
                <div class="text-secondary-as" style="font-size:0.75rem;">${window.ApiSentinel.escapeHtml(user.email)}</div>
              </li>
                <li><a class="dropdown-item py-2" href="/Account/Index"><i class="bi bi-person-gear me-2"></i>Account & Settings</a></li>
                <li><a class="dropdown-item py-2" href="/Environments/Index"><i class="bi bi-sliders me-2"></i>Environments</a></li>
                <li><a class="dropdown-item py-2" href="/Dashboard/Index"><i class="bi bi-house me-2"></i>Workspace Home</a></li>
              <li><hr class="dropdown-divider"></li>
                <li><a class="dropdown-item py-2 text-danger" href="/Account/Login"><i class="bi bi-box-arrow-right me-2"></i>Sign Out</a></li>
            </ul>
          </div>
        </div>
      `;
    }

    bindShellInteractions();
  }

  function bindShellInteractions() {
    const sidebar = document.getElementById('appSidebar');
    const toggleBtn = document.getElementById('mobileMenuToggle');
    let backdrop = document.getElementById('sidebarBackdrop');

    if (!backdrop && sidebar) {
      backdrop = document.createElement('div');
      backdrop.id = 'sidebarBackdrop';
      backdrop.className = 'sidebar-backdrop';
      document.body.appendChild(backdrop);
    }

    if (toggleBtn && sidebar) {
      toggleBtn.addEventListener('click', () => {
        sidebar.classList.toggle('open');
        backdrop.classList.toggle('show');
      });
    }

    if (backdrop && sidebar) {
      backdrop.addEventListener('click', () => {
        sidebar.classList.remove('open');
        backdrop.classList.remove('show');
      });
    }

    const markReadBtn = document.getElementById('markAllNotifRead');
    if (markReadBtn) {
      markReadBtn.addEventListener('click', (e) => {
        e.stopPropagation();
        const store = window.ApiSentinel.getStore();
        store.notifications.forEach((n) => { n.unread = false; });
        window.ApiSentinel.saveStore(store);
        const dot = document.querySelector('.topbar-notif-dot');
        if (dot) dot.remove();
        window.ApiSentinel.showToast('All notifications marked as read.', 'info');
      });
    }

    const searchInput = document.getElementById('globalQuickSearch');
    const resultsBox = document.getElementById('globalSearchResults');
    if (searchInput && resultsBox) {
      searchInput.addEventListener('input', () => {
        const q = searchInput.value.trim().toLowerCase();
        if (!q) {
          resultsBox.classList.remove('show');
          return;
        }
        const store = window.ApiSentinel.getStore();
        const matches = [];

        store.projects.forEach((p) => {
          if (p.name.toLowerCase().includes(q) || p.description.toLowerCase().includes(q)) {
            matches.push({
              label: p.name,
              meta: 'Project',
              href: `/Projects/Details/${encodeURIComponent(p.id)}`
            });
          }
        });

        store.apis.forEach((a) => {
          if (a.name.toLowerCase().includes(q) || a.baseUrl.toLowerCase().includes(q)) {
            matches.push({
              label: a.name,
              meta: `API • ${a.version}`,
                href: `/APIs/Details/${encodeURIComponent(a.id)}`
            });
          }
          a.endpoints.forEach((ep) => {
            if (ep.path.toLowerCase().includes(q) || ep.summary.toLowerCase().includes(q)) {
              matches.push({
                label: `${ep.method} ${ep.path}`,
                meta: a.name,
                href: `/Testing/Index?api=${encodeURIComponent(a.id)}&ep=${encodeURIComponent(ep.id)}`
              });
            }
          });
        });

        if (matches.length === 0) {
          resultsBox.innerHTML = `<div class="p-3 text-center small text-secondary-as">No matches found</div>`;
        } else {
          resultsBox.innerHTML = matches.slice(0, 7).map((m) => `
            <a href="${m.href}" class="search-result-item">
              <span class="fw-medium text-truncate">${window.ApiSentinel.escapeHtml(m.label)}</span>
              <span class="badge bg-light text-secondary border ms-2">${window.ApiSentinel.escapeHtml(m.meta)}</span>
            </a>
          `).join('');
        }
        resultsBox.classList.add('show');
      });

      document.addEventListener('click', (e) => {
        if (!searchInput.contains(e.target) && !resultsBox.contains(e.target)) {
          resultsBox.classList.remove('show');
        }
      });
    }
  }

  document.addEventListener('DOMContentLoaded', renderAppShell);
})(window, document);
