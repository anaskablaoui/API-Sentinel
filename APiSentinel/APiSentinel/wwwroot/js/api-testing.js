/* ==========================================================================
   API Sentinel — Interactive API Testing Workbench
   ========================================================================== */

(function (window, document) {
  'use strict';

  let lastResponseRaw = '';
  let isWrapped = false;
  let viewMode = 'pretty';

  const MOCK_BODIES = {
    'GET:/charges': {
      object: 'list',
      has_more: true,
      total_count: 142,
      data: [
        {
          id: 'ch_3Q9xK2L98a7f',
          amount: 14900,
          currency: 'usd',
          status: 'succeeded',
          customer: 'cus_99201_acme',
          payment_method: { type: 'card', brand: 'visa', last4: '4242' },
          created_at: '2026-12-08T08:42:11Z'
        },
        {
          id: 'ch_3Q9xJ8M11b2c',
          amount: 5400,
          currency: 'usd',
          status: 'succeeded',
          customer: 'cus_88412_northstar',
          payment_method: { type: 'card', brand: 'mastercard', last4: '8819' },
          created_at: '2026-12-08T08:19:04Z'
        }
      ]
    },
    'POST:/charges': {
      id: 'ch_3Q9xNew9910a',
      object: 'charge',
      amount: 24500,
      currency: 'usd',
      captured: true,
      status: 'succeeded',
      receipt_url: 'https://pay.fincore.io/receipts/ch_3Q9xNew9910a',
      created_at: '2026-12-08T09:02:15Z'
    },
    'GET:/userinfo': {
      sub: 'usr_0192837465',
      name: 'Elena Vance',
      email: 'elena.vance@apisentinel.io',
      email_verified: true,
      roles: ['api_architect', 'workspace_admin'],
      tenant_id: 'org_fincore_prod'
    },
    'PUT:/inventory': {
      error: {
        code: 'UPSTREAM_LOCK_TIMEOUT',
        message: 'Warehouse reservation node us-west-2b timed out after 500ms.',
        retryable: true,
        trace_id: 'tr_9918273645'
      }
    }
  };

  function initWorkbench() {
    if (!document.getElementById('sendRequestBtn')) return;

    const store = window.ApiSentinel.getStore();
    populateEnvironmentSelect(store);
    populatePresetEndpoints(store);

    // Load initial endpoint from URL or default
    const apiId = window.ApiSentinel.getQueryParam('api');
    const epId = window.ApiSentinel.getQueryParam('ep');
    if (apiId && epId) {
      loadEndpointIntoBuilder(store, apiId, epId);
    } else {
      addKvRow('paramsTableBody', 'limit', '10', true);
      addKvRow('paramsTableBody', 'status', 'succeeded', true);
      addKvRow('headersTableBody', 'Accept', 'application/json', true);
      addKvRow('headersTableBody', 'Content-Type', 'application/json', true);
      addKvRow('formBodyTableBody', 'grant_type', 'client_credentials', true);
      syncUrlPreview();
    }

    bindWorkbenchEvents(store);
    updateCurlSnippet();
  }

  function populateEnvironmentSelect(store) {
    const sel = document.getElementById('workbenchEnvSelect');
    if (!sel) return;
    sel.innerHTML = store.environments.map((env) =>
      `<option value="${window.ApiSentinel.escapeHtml(env.id)}" ${env.isDefault ? 'selected' : ''}>${window.ApiSentinel.escapeHtml(env.name)}</option>`
    ).join('');
  }

  function populatePresetEndpoints(store) {
    const listEl = document.getElementById('presetEndpointsList');
    if (!listEl) return;

    listEl.innerHTML = store.apis.map((api) => `
      <div class="mb-3">
        <div class="fw-semibold small text-dark mb-1 px-1">${window.ApiSentinel.escapeHtml(api.name)}</div>
        <div class="list-group list-group-flush">
          ${api.endpoints.map((ep) => `
            <button type="button"
              class="list-group-item list-group-item-action border-0 rounded-2 px-2 py-2 d-flex align-items-center gap-2 preset-ep-btn"
              data-api-id="${window.ApiSentinel.escapeHtml(api.id)}"
              data-ep-id="${window.ApiSentinel.escapeHtml(ep.id)}">
              ${window.ApiSentinel.methodBadge(ep.method)}
              <span class="font-mono small text-truncate">${window.ApiSentinel.escapeHtml(ep.path)}</span>
            </button>
          `).join('')}
        </div>
      </div>
    `).join('');

    listEl.querySelectorAll('.preset-ep-btn').forEach((btn) => {
      btn.addEventListener('click', () => {
        listEl.querySelectorAll('.preset-ep-btn').forEach((b) => b.classList.remove('bg-light-green'));
        btn.classList.add('bg-light-green');
        loadEndpointIntoBuilder(store, btn.dataset.apiId, btn.dataset.epId);
      });
    });
  }

  function loadEndpointIntoBuilder(store, apiId, epId) {
    const api = store.apis.find((a) => a.id === apiId);
    if (!api) return;
    const ep = api.endpoints.find((e) => e.id === epId) || api.endpoints[0];
    if (!ep) return;

    document.getElementById('requestMethodSelect').value = ep.method;
    document.getElementById('requestUrlInput').value = api.baseUrl + ep.path;

    // Clear and populate params
    document.getElementById('paramsTableBody').innerHTML = '';
    if (ep.method === 'GET' && ep.path === '/charges') {
      addKvRow('paramsTableBody', 'limit', '10', true);
      addKvRow('paramsTableBody', 'currency', 'usd', true);
    } else {
      addKvRow('paramsTableBody', '', '', true);
    }

    // Headers
    document.getElementById('headersTableBody').innerHTML = '';
    addKvRow('headersTableBody', 'Accept', 'application/json', true);
    addKvRow('headersTableBody', 'Content-Type', 'application/json', true);
    addKvRow('headersTableBody', 'X-Request-Source', 'api-sentinel-workbench', true);

    // Auth
    const authSelect = document.getElementById('authTypeSelect');
    if (ep.auth.toLowerCase().includes('bearer')) {
      authSelect.value = 'bearer';
      document.getElementById('authBearerToken').value = 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.sentinelDemoToken';
    } else if (ep.auth.toLowerCase().includes('api key')) {
      authSelect.value = 'apikey';
      document.getElementById('authApiKeyName').value = 'X-API-Key';
      document.getElementById('authApiKeyValue').value = '{{apiKey}}';
    } else if (ep.auth.toLowerCase().includes('basic')) {
      authSelect.value = 'basic';
      document.getElementById('authBasicUser').value = 'sentinel_client';
      document.getElementById('authBasicPass').value = 'secret_demo_99';
    } else {
      authSelect.value = 'none';
    }
    toggleAuthFields();

    // Body
    const rawBodyEl = document.getElementById('rawJsonBodyInput');
    if (['POST', 'PUT', 'PATCH'].includes(ep.method)) {
      document.getElementById('bodyModeJson').checked = true;
      rawBodyEl.value = JSON.stringify({
        amount: 24500,
        currency: 'usd',
        customer_id: 'cus_99201_acme',
        description: `Automated test for ${ep.path}`
      }, null, 2);
    } else {
      document.getElementById('bodyModeNone').checked = true;
      rawBodyEl.value = '';
    }
    toggleBodyMode();
    syncUrlFromParams();
    syncUrlPreview();
    updateCurlSnippet();
    window.ApiSentinel.showToast(`Loaded ${ep.method} ${ep.path}`, 'info');
  }

  function addKvRow(tbodyId, keyVal, valVal, enabled) {
    const tbody = document.getElementById(tbodyId);
    if (!tbody) return;
    const tr = document.createElement('tr');
    tr.innerHTML = `
      <td class="text-center" style="width:40px;">
        <input type="checkbox" class="form-check-input kv-enabled" ${enabled !== false ? 'checked' : ''}>
      </td>
      <td><input type="text" class="form-control form-control-sm kv-key" placeholder="Key" value="${window.ApiSentinel.escapeHtml(keyVal || '')}"></td>
      <td><input type="text" class="form-control form-control-sm kv-value" placeholder="Value" value="${window.ApiSentinel.escapeHtml(valVal || '')}"></td>
      <td class="text-end" style="width:44px;">
        <button type="button" class="btn btn-sm btn-link text-danger p-0 kv-remove" title="Remove row"><i class="bi bi-trash"></i></button>
      </td>
    `;
    tbody.appendChild(tr);

    tr.querySelector('.kv-remove').addEventListener('click', () => {
      tr.remove();
      if (tbodyId === 'paramsTableBody') syncUrlFromParams();
      syncUrlPreview();
      updateCurlSnippet();
    });

    tr.querySelectorAll('input').forEach((inp) => {
      inp.addEventListener('input', () => {
        if (tbodyId === 'paramsTableBody') syncUrlFromParams();
        syncUrlPreview();
        updateCurlSnippet();
      });
      inp.addEventListener('change', () => {
        if (tbodyId === 'paramsTableBody') syncUrlFromParams();
        syncUrlPreview();
        updateCurlSnippet();
      });
    });
  }

  function readKvRows(tbodyId) {
    const tbody = document.getElementById(tbodyId);
    if (!tbody) return [];
    const rows = [];
    tbody.querySelectorAll('tr').forEach((tr) => {
      const enabled = tr.querySelector('.kv-enabled')?.checked;
      const key = tr.querySelector('.kv-key')?.value.trim();
      const value = tr.querySelector('.kv-value')?.value.trim() || '';
      if (enabled && key) {
        rows.push({ key, value });
      }
    });
    return rows;
  }

  function syncUrlFromParams() {
    const urlInput = document.getElementById('requestUrlInput');
    if (!urlInput) return;
    const basePart = urlInput.value.split('?')[0];
    const params = readKvRows('paramsTableBody');
    if (params.length === 0) {
      urlInput.value = basePart;
      return;
    }
    const qs = params.map((p) => `${encodeURIComponent(p.key)}=${encodeURIComponent(p.value)}`).join('&');
    urlInput.value = `${basePart}?${qs}`;
  }

  function resolveEnvVariables(str, store) {
    const envId = document.getElementById('workbenchEnvSelect')?.value;
    const env = store.environments.find((e) => e.id === envId) || store.environments[0];
    if (!env || !str) return str;

    let resolved = str;
    env.variables.forEach((v) => {
      resolved = resolved.replaceAll(`{{${v.key}}}`, v.value);
    });
    return resolved;
  }

  function syncUrlPreview() {
    const store = window.ApiSentinel.getStore();
    const rawUrl = document.getElementById('requestUrlInput')?.value || '';
    const previewEl = document.getElementById('resolvedUrlPreview');
    if (previewEl) {
      previewEl.textContent = resolveEnvVariables(rawUrl, store);
    }
  }

  function toggleAuthFields() {
    const mode = document.getElementById('authTypeSelect')?.value || 'none';
    document.querySelectorAll('[data-auth-panel]').forEach((panel) => {
      panel.classList.toggle('d-none', panel.dataset.authPanel !== mode);
    });
    updateCurlSnippet();
  }

  function toggleBodyMode() {
    const mode = document.querySelector('input[name="bodyMode"]:checked')?.value || 'none';
    document.getElementById('bodyNonePanel')?.classList.toggle('d-none', mode !== 'none');
    document.getElementById('bodyJsonPanel')?.classList.toggle('d-none', mode !== 'json');
    document.getElementById('bodyFormPanel')?.classList.toggle('d-none', mode !== 'form');
    updateCurlSnippet();
  }

  function updateCurlSnippet() {
    const store = window.ApiSentinel.getStore();
    const method = document.getElementById('requestMethodSelect')?.value || 'GET';
    const url = resolveEnvVariables(document.getElementById('requestUrlInput')?.value || '', store);
    const headers = readKvRows('headersTableBody');
    const authType = document.getElementById('authTypeSelect')?.value;

    const lines = [`curl -X ${method} "${url}"`];
    headers.forEach((h) => {
      lines.push(`  -H "${h.key}: ${resolveEnvVariables(h.value, store)}"`);
    });

    if (authType === 'bearer') {
      const tok = document.getElementById('authBearerToken')?.value.trim();
      if (tok) lines.push(`  -H "Authorization: Bearer ${tok}"`);
    } else if (authType === 'apikey') {
      const kName = document.getElementById('authApiKeyName')?.value.trim() || 'X-API-Key';
      const kVal = resolveEnvVariables(document.getElementById('authApiKeyValue')?.value.trim() || '', store);
      if (kVal) lines.push(`  -H "${kName}: ${kVal}"`);
    } else if (authType === 'basic') {
      const user = document.getElementById('authBasicUser')?.value || '';
      lines.push(`  -u "${user}:********"`);
    }

    const bodyMode = document.querySelector('input[name="bodyMode"]:checked')?.value;
    if (bodyMode === 'json') {
      const bodyStr = document.getElementById('rawJsonBodyInput')?.value.trim();
      if (bodyStr && !['GET', 'HEAD'].includes(method)) {
        lines.push(`  -d '${bodyStr.replace(/\n/g, ' ')}'`);
      }
    }

    const curlEl = document.getElementById('curlPreviewCode');
    if (curlEl) curlEl.textContent = lines.join(' \\\n');
  }

  function executeSimulatedRequest() {
    const sendBtn = document.getElementById('sendRequestBtn');
    const store = window.ApiSentinel.getStore();
    const method = document.getElementById('requestMethodSelect').value;
    const rawUrl = document.getElementById('requestUrlInput').value.trim();
    const resolvedUrl = resolveEnvVariables(rawUrl, store);

    if (!resolvedUrl) {
      window.ApiSentinel.showToast('Please enter a valid request URL.', 'warning');
      return;
    }

    sendBtn.disabled = true;
    sendBtn.innerHTML = `<span class="spinner-border spinner-border-sm me-1"></span> Sending...`;

    const startDelay = 160 + Math.floor(Math.random() * 240);

    setTimeout(() => {
      sendBtn.disabled = false;
      sendBtn.innerHTML = `<i class="bi bi-send-fill me-1"></i> Send`;

      const result = generateMockResponse(method, resolvedUrl);
      renderResponse(result);
      recordExecutionInHistory(store, method, resolvedUrl, result);
      updateCurlSnippet();
    }, startDelay);
  }

  function generateMockResponse(method, url) {
    const lowerUrl = url.toLowerCase();
    let httpStatus = 200;
    let statusText = 'OK';
    let latencyMs = 95 + Math.floor(Math.random() * 110);
    let payload;

    const authType = document.getElementById('authTypeSelect').value;
    const bodyMode = document.querySelector('input[name="bodyMode"]:checked')?.value;
    let parsedBody = null;

    if (bodyMode === 'json') {
      const txt = document.getElementById('rawJsonBodyInput').value.trim();
      if (txt) {
        try {
          parsedBody = JSON.parse(txt);
        } catch (err) {
          httpStatus = 400;
          statusText = 'Bad Request';
          payload = {
            error: {
              code: 'INVALID_JSON_PAYLOAD',
              message: 'Malformed JSON body: ' + err.message,
              timestamp: new Date().toISOString()
            }
          };
        }
      }
    }

    if (!payload) {
      if (lowerUrl.includes('/reservations')) {
        httpStatus = 503;
        statusText = 'Service Unavailable';
        latencyMs = 518;
        payload = MOCK_BODIES['PUT:/inventory'];
      } else if (lowerUrl.includes('/userinfo')) {
        payload = MOCK_BODIES['GET:/userinfo'];
      } else if (lowerUrl.includes('/charges') && method === 'POST') {
        httpStatus = 201;
        statusText = 'Created';
        payload = Object.assign({}, MOCK_BODIES['POST:/charges'], parsedBody || {});
      } else if (lowerUrl.includes('/charges') && method === 'GET') {
        payload = MOCK_BODIES['GET:/charges'];
      } else if (method === 'DELETE') {
        httpStatus = 204;
        statusText = 'No Content';
        payload = {
          deleted: true,
          resource: url,
          timestamp: new Date().toISOString()
        };
      } else {
        httpStatus = method === 'POST' ? 201 : 200;
        statusText = method === 'POST' ? 'Created' : 'OK';
        payload = {
          status: 'success',
          method: method,
          endpoint: url,
          auth_mode: authType,
          request_echo: parsedBody || readKvRows('paramsTableBody'),
          trace_id: 'tr_' + Math.random().toString(36).substring(2, 10),
          server_time: new Date().toISOString()
        };
      }
    }

    const bodyText = JSON.stringify(payload, null, 2);
    const bytes = new Blob([bodyText]).size;
    const sizeLabel = bytes >= 1024 ? `${(bytes / 1024).toFixed(2)} KB` : `${bytes} B`;

    const responseHeaders = [
      { name: 'Content-Type', value: 'application/json; charset=utf-8' },
      { name: 'X-Request-Id', value: 'req_' + Math.random().toString(36).substring(2, 11) },
      { name: 'X-RateLimit-Remaining', value: '994 / 1000' },
      { name: 'Cache-Control', value: 'no-store, max-age=0' },
      { name: 'Server', value: 'api-sentinel-gateway/2.4' },
      { name: 'Date', value: new Date().toUTCString() }
    ];

    const maxLatency = parseInt(document.getElementById('assertLatencyInput')?.value || '500', 10);
    const expectedStatus = parseInt(document.getElementById('assertStatusInput')?.value || '200', 10);

    const assertions = [
      {
        name: `Status code equals ${expectedStatus} (or 2xx)`,
        passed: httpStatus >= 200 && httpStatus < 300 && (expectedStatus === httpStatus || expectedStatus === 200),
        actual: `${httpStatus} ${statusText}`
      },
      {
        name: `Response time < ${maxLatency} ms`,
        passed: latencyMs < maxLatency,
        actual: `${latencyMs} ms`
      },
      {
        name: 'Response Content-Type is application/json',
        passed: true,
        actual: 'application/json; charset=utf-8'
      }
    ];

    return { httpStatus, statusText, latencyMs, sizeLabel, bodyText, responseHeaders, assertions };
  }

  function renderResponse(res) {
    lastResponseRaw = res.bodyText;

    const statusBadge = document.getElementById('respStatusBadge');
    const isOk = res.httpStatus >= 200 && res.httpStatus < 300;
    const isWarn = res.httpStatus >= 400 && res.httpStatus < 500;
    statusBadge.className = `status-pill ${isOk ? 'status-passed' : (isWarn ? 'status-warning' : 'status-failed')}`;
    statusBadge.textContent = `${res.httpStatus} ${res.statusText}`;

    document.getElementById('respTimeValue').textContent = `${res.latencyMs} ms`;
    document.getElementById('respSizeValue').textContent = res.sizeLabel;
    document.getElementById('respEmptyBanner')?.classList.add('d-none');
    document.getElementById('respMetaBar')?.classList.remove('d-none');

    renderResponseBody();

    // Render Response Headers
    const hdrBody = document.getElementById('respHeadersBody');
    if (hdrBody) {
      hdrBody.innerHTML = res.responseHeaders.map((h) => `
        <tr>
          <td class="font-mono fw-semibold text-dark">${window.ApiSentinel.escapeHtml(h.name)}</td>
          <td class="font-mono text-secondary-as">${window.ApiSentinel.escapeHtml(h.value)}</td>
        </tr>
      `).join('');
    }

    // Render Assertions
    const assertBody = document.getElementById('respAssertionsList');
    if (assertBody) {
      assertBody.innerHTML = res.assertions.map((a) => `
        <div class="d-flex align-items-center justify-content-between p-2 border rounded mb-2">
          <div class="d-flex align-items-center gap-2">
            <i class="bi ${a.passed ? 'bi-check-circle-fill text-accent' : 'bi-x-circle-fill text-danger'}"></i>
            <span class="small fw-medium">${window.ApiSentinel.escapeHtml(a.name)}</span>
          </div>
          <span class="badge bg-light text-dark border font-mono">${window.ApiSentinel.escapeHtml(a.actual)}</span>
        </div>
      `).join('');
    }
  }

  function renderResponseBody() {
    const codeEl = document.getElementById('respBodyCode');
    if (!codeEl) return;
    codeEl.classList.toggle('wrap-lines', isWrapped);

    if (!lastResponseRaw) {
      codeEl.textContent = '// Send a request to inspect the formatted response body.';
      return;
    }

    if (viewMode === 'pretty') {
      codeEl.innerHTML = window.ApiSentinel.syntaxHighlightJson(lastResponseRaw);
    } else {
      codeEl.textContent = lastResponseRaw;
    }
  }

  function recordExecutionInHistory(store, method, url, res) {
    const envSelect = document.getElementById('workbenchEnvSelect');
    const envName = envSelect ? envSelect.options[envSelect.selectedIndex]?.text : 'Production';

    let pathname = url;
    try {
      pathname = new URL(url).pathname + new URL(url).search;
    } catch (e) {
      // Keep raw URL
    }

    const passedCount = res.assertions.filter((a) => a.passed).length;
    const newRun = {
      id: 'run-' + (9402 + store.executions.length),
      projectId: 'proj-payments',
      projectName: 'Workbench Ad-hoc',
      apiName: 'API Testing Workbench',
      method: method,
      endpoint: pathname,
      environment: envName,
      status: res.httpStatus >= 200 && res.httpStatus < 300 ? 'passed' : 'failed',
      httpStatus: res.httpStatus,
      latencyMs: res.latencyMs,
      size: res.sizeLabel,
      executedAt: new Date().toISOString().replace('T', ' ').substring(0, 19),
      assertionsPassed: passedCount,
      assertionsTotal: res.assertions.length
    };

    store.executions.unshift(newRun);
    if (store.executions.length > 30) store.executions.length = 30;
    window.ApiSentinel.saveStore(store);
  }

  function bindWorkbenchEvents(store) {
    document.getElementById('addParamRowBtn')?.addEventListener('click', () => addKvRow('paramsTableBody', '', '', true));
    document.getElementById('addHeaderRowBtn')?.addEventListener('click', () => addKvRow('headersTableBody', '', '', true));
    document.getElementById('addFormRowBtn')?.addEventListener('click', () => addKvRow('formBodyTableBody', '', '', true));

    document.getElementById('requestMethodSelect')?.addEventListener('change', updateCurlSnippet);
    document.getElementById('workbenchEnvSelect')?.addEventListener('change', () => {
      syncUrlPreview();
      updateCurlSnippet();
    });

    document.getElementById('requestUrlInput')?.addEventListener('input', () => {
      syncUrlPreview();
      updateCurlSnippet();
    });

    document.getElementById('authTypeSelect')?.addEventListener('change', toggleAuthFields);
    ['authBearerToken', 'authBasicUser', 'authBasicPass', 'authApiKeyName', 'authApiKeyValue'].forEach((id) => {
      document.getElementById(id)?.addEventListener('input', updateCurlSnippet);
    });

    document.querySelectorAll('input[name="bodyMode"]').forEach((radio) => {
      radio.addEventListener('change', toggleBodyMode);
    });

    document.getElementById('rawJsonBodyInput')?.addEventListener('input', updateCurlSnippet);

    document.getElementById('beautifyJsonBtn')?.addEventListener('click', () => {
      const area = document.getElementById('rawJsonBodyInput');
      try {
        const parsed = JSON.parse(area.value);
        area.value = JSON.stringify(parsed, null, 2);
        window.ApiSentinel.showToast('JSON formatted successfully.', 'success');
      } catch (e) {
        window.ApiSentinel.showToast('Invalid JSON: ' + e.message, 'error');
      }
    });

    document.getElementById('sendRequestBtn')?.addEventListener('click', executeSimulatedRequest);

    document.getElementById('togglePrettyBtn')?.addEventListener('click', () => {
      viewMode = 'pretty';
      document.getElementById('togglePrettyBtn').classList.add('active');
      document.getElementById('toggleRawBtn').classList.remove('active');
      renderResponseBody();
    });

    document.getElementById('toggleRawBtn')?.addEventListener('click', () => {
      viewMode = 'raw';
      document.getElementById('toggleRawBtn').classList.add('active');
      document.getElementById('togglePrettyBtn').classList.remove('active');
      renderResponseBody();
    });

    document.getElementById('toggleWrapBtn')?.addEventListener('click', (e) => {
      isWrapped = !isWrapped;
      e.currentTarget.classList.toggle('active', isWrapped);
      renderResponseBody();
    });

    document.getElementById('copyResponseBtn')?.addEventListener('click', () => {
      if (!lastResponseRaw) return;
      navigator.clipboard?.writeText(lastResponseRaw).then(() => {
        window.ApiSentinel.showToast('Response body copied to clipboard.', 'success');
      });
    });

    document.getElementById('copyCurlBtn')?.addEventListener('click', () => {
      const text = document.getElementById('curlPreviewCode')?.textContent || '';
      navigator.clipboard?.writeText(text).then(() => {
        window.ApiSentinel.showToast('cURL command copied.', 'info');
      });
    });

    // Clear unused param warning check
    void store;
  }

  document.addEventListener('DOMContentLoaded', initWorkbench);
})(window, document);
