/* ==========================================================================
   API Sentinel — Core Data Store, Seed Data & Shared Utilities
   ========================================================================== */

(function (window) {
  'use strict';

  const STORAGE_KEY = 'api_sentinel_store_v1';

  const DEFAULT_STORE = {
    user: {
      name: 'Elena Vance',
      initials: 'EV',
      email: 'elena.vance@apisentinel.io',
      role: 'Lead API Architect',
      workspace: 'FinCore Cloud Platform',
      timezone: 'UTC-05:00 (Eastern Time)'
    },
    projects: [
      {
        id: 'proj-payments',
        name: 'Payments Gateway',
        slug: 'payments-gateway',
        description: 'Core card processing, webhooks, refunds, and PCI-compliant ledger endpoints.',
        environment: 'Production',
        status: 'operational',
        owner: 'Elena Vance',
        baseUrl: 'https://api.fincore.io/payments/v2',
        updatedAt: '2 hours ago'
      },
      {
        id: 'proj-identity',
        name: 'Identity & Auth Service',
        slug: 'identity-auth',
        description: 'OAuth 2.1 token issuance, MFA verification, RBAC roles, and session introspection.',
        environment: 'Production',
        status: 'operational',
        owner: 'Marcus Chen',
        baseUrl: 'https://auth.fincore.io/v1',
        updatedAt: '45 mins ago'
      },
      {
        id: 'proj-orders',
        name: 'Order Fulfillment API',
        slug: 'order-fulfillment',
        description: 'Cart checkout orchestration, inventory reservation, and carrier tracking webhooks.',
        environment: 'Staging',
        status: 'degraded',
        owner: 'Priya Nair',
        baseUrl: 'https://staging-orders.fincore.io/v3',
        updatedAt: '12 mins ago'
      },
      {
        id: 'proj-analytics',
        name: 'Telemetry & Billing',
        slug: 'telemetry-billing',
        description: 'Usage metering ingestion, invoice PDF generation, and quota alerts.',
        environment: 'Production',
        status: 'operational',
        owner: 'Daniel Brooks',
        baseUrl: 'https://billing.fincore.io/v1',
        updatedAt: '1 day ago'
      }
    ],
    apis: [
      {
        id: 'api-checkout',
        projectId: 'proj-payments',
        name: 'Checkout & Charges API',
        version: 'v2.4.0',
        protocol: 'REST / JSON',
        baseUrl: 'https://api.fincore.io/payments/v2',
        authType: 'Bearer Token',
        status: 'operational',
        uptime: '99.98%',
        avgLatency: 118,
        description: 'Handles payment intents, card captures, and instant refunds.',
        endpoints: [
          { id: 'ep-1', method: 'GET', path: '/charges', summary: 'List payment charges', auth: 'Bearer', lastStatus: 200, avgMs: 104 },
          { id: 'ep-2', method: 'POST', path: '/charges', summary: 'Create a payment charge', auth: 'Bearer', lastStatus: 201, avgMs: 148 },
          { id: 'ep-3', method: 'GET', path: '/charges/{id}', summary: 'Retrieve charge details', auth: 'Bearer', lastStatus: 200, avgMs: 92 },
          { id: 'ep-4', method: 'POST', path: '/charges/{id}/refund', summary: 'Issue partial or full refund', auth: 'Bearer', lastStatus: 200, avgMs: 165 },
          { id: 'ep-5', method: 'DELETE', path: '/charges/{id}/metadata', summary: 'Clear custom charge metadata', auth: 'Bearer', lastStatus: 204, avgMs: 89 }
        ]
      },
      {
        id: 'api-webhooks',
        projectId: 'proj-payments',
        name: 'Merchant Webhooks API',
        version: 'v2.1.0',
        protocol: 'REST / JSON',
        baseUrl: 'https://api.fincore.io/payments/v2',
        authType: 'API Key',
        status: 'operational',
        uptime: '99.95%',
        avgLatency: 134,
        description: 'Subscribe and replay asynchronous payment event deliveries.',
        endpoints: [
          { id: 'ep-6', method: 'GET', path: '/webhooks', summary: 'List registered webhook endpoints', auth: 'API Key', lastStatus: 200, avgMs: 112 },
          { id: 'ep-7', method: 'POST', path: '/webhooks', summary: 'Register webhook listener', auth: 'API Key', lastStatus: 201, avgMs: 141 },
          { id: 'ep-8', method: 'PATCH', path: '/webhooks/{id}', summary: 'Update webhook event filters', auth: 'API Key', lastStatus: 200, avgMs: 129 }
        ]
      },
      {
        id: 'api-oauth',
        projectId: 'proj-identity',
        name: 'OAuth Token & Session API',
        version: 'v1.8.2',
        protocol: 'REST / JSON',
        baseUrl: 'https://auth.fincore.io/v1',
        authType: 'Basic / OAuth2',
        status: 'operational',
        uptime: '99.99%',
        avgLatency: 74,
        description: 'Token exchange, refresh rotation, and JWKS discovery.',
        endpoints: [
          { id: 'ep-9', method: 'POST', path: '/oauth/token', summary: 'Issue access and refresh tokens', auth: 'Basic', lastStatus: 200, avgMs: 82 },
          { id: 'ep-10', method: 'GET', path: '/userinfo', summary: 'Fetch authenticated user claims', auth: 'Bearer', lastStatus: 200, avgMs: 64 },
          { id: 'ep-11', method: 'POST', path: '/oauth/revoke', summary: 'Revoke active session token', auth: 'Bearer', lastStatus: 200, avgMs: 71 }
        ]
      },
      {
        id: 'api-inventory',
        projectId: 'proj-orders',
        name: 'Warehouse Inventory API',
        version: 'v3.0.1',
        protocol: 'REST / JSON',
        baseUrl: 'https://staging-orders.fincore.io/v3',
        authType: 'Bearer Token',
        status: 'degraded',
        uptime: '98.42%',
        avgLatency: 312,
        description: 'Real-time SKU stock reservation across regional fulfillment centers.',
        endpoints: [
          { id: 'ep-12', method: 'GET', path: '/inventory/skus', summary: 'Query SKU availability', auth: 'Bearer', lastStatus: 200, avgMs: 280 },
          { id: 'ep-13', method: 'PUT', path: '/inventory/reservations/{id}', summary: 'Update stock reservation TTL', auth: 'Bearer', lastStatus: 503, avgMs: 540 },
          { id: 'ep-14', method: 'POST', path: '/inventory/commit', summary: 'Commit reserved order stock', auth: 'Bearer', lastStatus: 200, avgMs: 215 }
        ]
      },
      {
        id: 'api-invoices',
        projectId: 'proj-analytics',
        name: 'Usage & Invoicing API',
        version: 'v1.3.0',
        protocol: 'REST / JSON',
        baseUrl: 'https://billing.fincore.io/v1',
        authType: 'API Key',
        status: 'operational',
        uptime: '99.91%',
        avgLatency: 146,
        description: 'Customer usage snapshots, invoice line items, and credit notes.',
        endpoints: [
          { id: 'ep-15', method: 'GET', path: '/invoices', summary: 'List customer invoices', auth: 'API Key', lastStatus: 200, avgMs: 138 },
          { id: 'ep-16', method: 'POST', path: '/meters/events', summary: 'Ingest metered usage batch', auth: 'API Key', lastStatus: 202, avgMs: 154 },
          { id: 'ep-17', method: 'DELETE', path: '/invoices/{id}/draft', summary: 'Discard draft invoice', auth: 'API Key', lastStatus: 200, avgMs: 121 }
        ]
      }
    ],
    executions: [
      {
        id: 'run-9401',
        projectId: 'proj-payments',
        projectName: 'Payments Gateway',
        apiName: 'Checkout & Charges API',
        method: 'POST',
        endpoint: '/charges',
        environment: 'Production',
        status: 'passed',
        httpStatus: 201,
        latencyMs: 142,
        size: '1.8 KB',
        executedAt: '2026-12-08 08:54:12',
        assertionsPassed: 4,
        assertionsTotal: 4
      },
      {
        id: 'run-9400',
        projectId: 'proj-orders',
        projectName: 'Order Fulfillment API',
        apiName: 'Warehouse Inventory API',
        method: 'PUT',
        endpoint: '/inventory/reservations/res_8812',
        environment: 'Staging',
        status: 'failed',
        httpStatus: 503,
        latencyMs: 540,
        size: '0.6 KB',
        executedAt: '2026-12-08 08:48:03',
        assertionsPassed: 1,
        assertionsTotal: 3
      },
      {
        id: 'run-9399',
        projectId: 'proj-identity',
        projectName: 'Identity & Auth Service',
        apiName: 'OAuth Token & Session API',
        method: 'GET',
        endpoint: '/userinfo',
        environment: 'Production',
        status: 'passed',
        httpStatus: 200,
        latencyMs: 64,
        size: '1.1 KB',
        executedAt: '2026-12-08 08:41:50',
        assertionsPassed: 3,
        assertionsTotal: 3
      },
      {
        id: 'run-9398',
        projectId: 'proj-payments',
        projectName: 'Payments Gateway',
        apiName: 'Merchant Webhooks API',
        method: 'PATCH',
        endpoint: '/webhooks/wh_209',
        environment: 'Production',
        status: 'passed',
        httpStatus: 200,
        latencyMs: 129,
        size: '0.9 KB',
        executedAt: '2026-12-08 08:30:19',
        assertionsPassed: 3,
        assertionsTotal: 3
      },
      {
        id: 'run-9397',
        projectId: 'proj-analytics',
        projectName: 'Telemetry & Billing',
        apiName: 'Usage & Invoicing API',
        method: 'GET',
        endpoint: '/invoices?status=open',
        environment: 'Production',
        status: 'passed',
        httpStatus: 200,
        latencyMs: 138,
        size: '4.3 KB',
        executedAt: '2026-12-08 08:15:44',
        assertionsPassed: 5,
        assertionsTotal: 5
      },
      {
        id: 'run-9396',
        projectId: 'proj-orders',
        projectName: 'Order Fulfillment API',
        apiName: 'Warehouse Inventory API',
        method: 'DELETE',
        endpoint: '/inventory/reservations/expired',
        environment: 'Staging',
        status: 'failed',
        httpStatus: 404,
        latencyMs: 195,
        size: '0.4 KB',
        executedAt: '2026-12-08 07:59:10',
        assertionsPassed: 0,
        assertionsTotal: 2
      }
    ],
    environments: [
      {
        id: 'env-prod',
        name: 'Production',
        description: 'Live customer-facing production endpoints with strict rate limits.',
        isDefault: true,
        variables: [
          { key: 'baseUrl', value: 'https://api.fincore.io/payments/v2', secret: false },
          { key: 'authUrl', value: 'https://auth.fincore.io/v1', secret: false },
          { key: 'apiKey', value: 'sk_live_98a7f6e5d4c3b2a10099', secret: true },
          { key: 'timeoutMs', value: '5000', secret: false }
        ]
      },
      {
        id: 'env-staging',
        name: 'Staging',
        description: 'Pre-release integration cluster mirrored with anonymized datasets.',
        isDefault: false,
        variables: [
          { key: 'baseUrl', value: 'https://staging-orders.fincore.io/v3', secret: false },
          { key: 'authUrl', value: 'https://staging-auth.fincore.io/v1', secret: false },
          { key: 'apiKey', value: 'sk_test_4421b9e00c11f8821', secret: true },
          { key: 'timeoutMs', value: '8000', secret: false }
        ]
      },
      {
        id: 'env-dev',
        name: 'Development',
        description: 'Sandbox environment for schema prototyping and mock validation.',
        isDefault: false,
        variables: [
          { key: 'baseUrl', value: 'https://sandbox.fincore.io/v2', secret: false },
          { key: 'authUrl', value: 'https://sandbox-auth.fincore.io/v1', secret: false },
          { key: 'apiKey', value: 'sk_dev_local_000111222333', secret: true },
          { key: 'timeoutMs', value: '12000', secret: false }
        ]
      }
    ],
    monitors: [
      {
        id: 'mon-1',
        name: 'Payments /charges Health Check',
        project: 'Payments Gateway',
        method: 'GET',
        url: 'https://api.fincore.io/payments/v2/charges?limit=1',
        interval: '1 min',
        region: 'US-East',
        uptime24h: '100.0%',
        uptime7d: '99.98%',
        latencyMs: 108,
        status: 'operational',
        active: true,
        history: [1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1]
      },
      {
        id: 'mon-2',
        name: 'OAuth Token Endpoint',
        project: 'Identity & Auth Service',
        method: 'POST',
        url: 'https://auth.fincore.io/v1/oauth/token',
        interval: '1 min',
        region: 'EU-West',
        uptime24h: '100.0%',
        uptime7d: '99.99%',
        latencyMs: 76,
        status: 'operational',
        active: true,
        history: [1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1]
      },
      {
        id: 'mon-3',
        name: 'Warehouse Reservation TTL',
        project: 'Order Fulfillment API',
        method: 'PUT',
        url: 'https://staging-orders.fincore.io/v3/inventory/reservations/probe',
        interval: '5 min',
        region: 'US-West',
        uptime24h: '94.2%',
        uptime7d: '98.42%',
        latencyMs: 492,
        status: 'degraded',
        active: true,
        history: [1, 1, 0, 1, 2, 1, 1, 2, 0, 1, 2, 1]
      },
      {
        id: 'mon-4',
        name: 'Billing Invoices Listing',
        project: 'Telemetry & Billing',
        method: 'GET',
        url: 'https://billing.fincore.io/v1/invoices',
        interval: '5 min',
        region: 'US-East',
        uptime24h: '99.9%',
        uptime7d: '99.91%',
        latencyMs: 142,
        status: 'operational',
        active: true,
        history: [1, 1, 1, 1, 2, 1, 1, 1, 1, 1, 1, 1]
      }
    ],
    notifications: [
      { id: 'n1', title: 'High latency detected on Warehouse Inventory API', time: '12 mins ago', type: 'warning', unread: true },
      { id: 'n2', title: 'Payments Gateway regression suite passed (24/24)', time: '38 mins ago', type: 'success', unread: true },
      { id: 'n3', title: 'OpenAPI spec v2.4.0 imported by Marcus Chen', time: '3 hours ago', type: 'info', unread: false }
    ]
  };

  function getStore() {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (raw) {
        return JSON.parse(raw);
      }
    } catch (err) {
      // Fallback to default seed if storage is unavailable
    }
    const clone = JSON.parse(JSON.stringify(DEFAULT_STORE));
    saveStore(clone);
    return clone;
  }

  function saveStore(data) {
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(data));
    } catch (err) {
      // Ignore storage quota issues in standalone mode
    }
  }

  function resetStore() {
    const clone = JSON.parse(JSON.stringify(DEFAULT_STORE));
    saveStore(clone);
    return clone;
  }

  function escapeHtml(str) {
    return String(str)
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;')
      .replace(/'/g, '&#39;');
  }

  function methodBadge(method) {
    const m = (method || 'GET').toUpperCase();
    return `<span class="method-badge method-${escapeHtml(m)}">${escapeHtml(m)}</span>`;
  }

  function statusPill(status) {
    const s = (status || 'operational').toLowerCase();
    const labelMap = {
      operational: 'Operational',
      passed: 'Passed',
      success: 'Success',
      degraded: 'Degraded',
      warning: 'Warning',
      failed: 'Failed',
      error: 'Error',
      outage: 'Outage',
      paused: 'Paused'
    };
    const label = labelMap[s] || s;
    return `<span class="status-pill status-${escapeHtml(s)}">${escapeHtml(label)}</span>`;
  }

  function syntaxHighlightJson(jsonInput) {
    let jsonStr = typeof jsonInput === 'string'
      ? jsonInput
      : JSON.stringify(jsonInput, null, 2);

    try {
      jsonStr = JSON.stringify(JSON.parse(jsonStr), null, 2);
    } catch (e) {
      return escapeHtml(jsonStr);
    }

    const escaped = escapeHtml(jsonStr);
    return escaped.replace(
      /("(\\u[a-zA-Z0-9]{4}|\\[^u]|[^\\"])*"(\s*:)?|\b(true|false|null)\b|-?\d+(?:\.\d*)?(?:[eE][+\-]?\d+)?)/g,
      function (match) {
        let cls = 'json-number';
        if (/^"/.test(match)) {
          cls = /:$/.test(match) ? 'json-key' : 'json-string';
        } else if (/true|false/.test(match)) {
          cls = 'json-boolean';
        } else if (/null/.test(match)) {
          cls = 'json-null';
        }
        return `<span class="${cls}">${match}</span>`;
      }
    );
  }

  function showToast(message, variant) {
    const type = variant || 'success';
    let container = document.getElementById('asToastContainer');
    if (!container) {
      container = document.createElement('div');
      container.id = 'asToastContainer';
      container.className = 'as-toast-container';
      document.body.appendChild(container);
    }

    const iconMap = {
      success: 'bi-check-circle-fill text-accent',
      error: 'bi-exclamation-octagon-fill text-danger',
      warning: 'bi-exclamation-triangle-fill text-warning',
      info: 'bi-info-circle-fill text-royal'
    };

    const toastEl = document.createElement('div');
    toastEl.className = 'toast show align-items-center bg-white border shadow-sm mb-2';
    toastEl.setAttribute('role', 'alert');
    toastEl.innerHTML = `
      <div class="d-flex align-items-center px-3 py-2 gap-2">
        <i class="bi ${iconMap[type] || iconMap.info}"></i>
        <div class="toast-body p-0 small fw-medium text-dark">${escapeHtml(message)}</div>
        <button type="button" class="btn-close ms-2" aria-label="Close"></button>
      </div>
    `;

    const closeBtn = toastEl.querySelector('.btn-close');
    closeBtn.addEventListener('click', () => toastEl.remove());
    container.appendChild(toastEl);

    setTimeout(() => {
      if (toastEl.parentNode) toastEl.remove();
    }, 3400);
  }

  function getQueryParam(name) {
    const params = new URLSearchParams(window.location.search);
    return params.get(name);
  }

  window.ApiSentinel = {
    getStore,
    saveStore,
    resetStore,
    escapeHtml,
    methodBadge,
    statusPill,
    syntaxHighlightJson,
    showToast,
    getQueryParam
  };
})(window);
