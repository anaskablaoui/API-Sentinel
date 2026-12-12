/* ==========================================================================
   API Sentinel — Dashboard Analytics, Charts & Health Overview
   ========================================================================== */

(function (window, document) {
  'use strict';

  let activityChart = null;
  let successRateChart = null;

  const ACTIVITY_DATASETS = {
    '7d': {
      labels: ['Dec 2', 'Dec 3', 'Dec 4', 'Dec 5', 'Dec 6', 'Dec 7', 'Dec 8'],
      passed: [184, 212, 198, 240, 226, 265, 294],
      failed: [11, 8, 15, 9, 6, 12, 7]
    },
    '14d': {
      labels: ['Nov 25', 'Nov 27', 'Nov 29', 'Dec 1', 'Dec 3', 'Dec 5', 'Dec 7', 'Dec 8'],
      passed: [160, 175, 190, 205, 212, 240, 265, 294],
      failed: [14, 10, 12, 9, 8, 9, 12, 7]
    },
    '30d': {
      labels: ['Wk 1', 'Wk 2', 'Wk 3', 'Wk 4'],
      passed: [980, 1140, 1285, 1520],
      failed: [64, 58, 49, 36]
    }
  };

  function initDashboard() {
    if (!document.getElementById('testActivityChart')) return;

    const store = window.ApiSentinel.getStore();
    renderKpis(store);
    renderRecentExecutions(store);
    renderApiHealth(store);
    renderActivityChart('7d');
    renderSuccessRateChart(store);

    document.querySelectorAll('[data-range]').forEach((btn) => {
      btn.addEventListener('click', () => {
        document.querySelectorAll('[data-range]').forEach((b) => b.classList.remove('active'));
        btn.classList.add('active');
        renderActivityChart(btn.dataset.range);
      });
    });
  }

  function renderKpis(store) {
    const totalProjects = store.projects.length;
    const totalApis = store.apis.length;

    const baseTests = 1240;
    const recentPassed = store.executions.filter((e) => e.status === 'passed').length;
    const recentFailed = store.executions.filter((e) => e.status === 'failed').length;

    const totalTests = baseTests + store.executions.length;
    const passedTests = 1178 + recentPassed;
    const failedTests = totalTests - passedTests + (recentFailed > 0 ? 0 : 0);

    const avgLatency = store.executions.length
      ? Math.round(store.executions.reduce((acc, item) => acc + item.latencyMs, 0) / store.executions.length)
      : 142;

    const passRate = ((passedTests / totalTests) * 100).toFixed(1);

    setText('kpiProjects', totalProjects);
    setText('kpiApis', totalApis);
    setText('kpiTotalTests', totalTests.toLocaleString());
    setText('kpiPassedTests', passedTests.toLocaleString());
    setText('kpiFailedTests', failedTests.toLocaleString());
    setText('kpiPassRate', `${passRate}% pass rate`);
    setText('kpiAvgLatency', `${avgLatency} ms`);
  }

  function setText(id, val) {
    const el = document.getElementById(id);
    if (el) el.textContent = val;
  }

  function renderRecentExecutions(store) {
    const tbody = document.getElementById('recentExecutionsBody');
    if (!tbody) return;

    const rows = store.executions.slice(0, 6).map((run) => `
      <tr>
        <td class="fw-medium">
          <a href="test-results.html?run=${encodeURIComponent(run.id)}" class="text-decoration-none">${window.ApiSentinel.escapeHtml(run.id)}</a>
        </td>
        <td>
          <div class="fw-medium">${window.ApiSentinel.escapeHtml(run.apiName)}</div>
          <div class="text-secondary-as" style="font-size:0.75rem;">${window.ApiSentinel.escapeHtml(run.projectName)}</div>
        </td>
        <td>
          <div class="d-flex align-items-center gap-2">
            ${window.ApiSentinel.methodBadge(run.method)}
            <code class="text-dark small">${window.ApiSentinel.escapeHtml(run.endpoint)}</code>
          </div>
        </td>
        <td><span class="badge bg-light text-dark border fw-normal">${window.ApiSentinel.escapeHtml(run.environment)}</span></td>
        <td>${window.ApiSentinel.statusPill(run.status)}</td>
        <td class="font-mono small">${run.latencyMs} ms</td>
        <td class="text-secondary-as small">${window.ApiSentinel.escapeHtml(run.executedAt)}</td>
        <td class="text-end">
          <a href="test-results.html?run=${encodeURIComponent(run.id)}" class="btn btn-sm btn-outline-royal">Inspect</a>
        </td>
      </tr>
    `).join('');

    tbody.innerHTML = rows;
  }

  function renderApiHealth(store) {
    const container = document.getElementById('apiHealthList');
    if (!container) return;

    container.innerHTML = store.apis.map((api) => `
      <div class="d-flex align-items-center justify-content-between py-2 border-bottom">
        <div class="min-width-0 pe-2">
          <a href="api-details.html?id=${encodeURIComponent(api.id)}" class="fw-semibold text-dark d-block text-truncate">
            ${window.ApiSentinel.escapeHtml(api.name)}
          </a>
          <div class="text-secondary-as" style="font-size:0.75rem;">
            ${window.ApiSentinel.escapeHtml(api.version)} &bull; ${api.endpoints.length} endpoints &bull; ${api.avgLatency} ms avg
          </div>
        </div>
        <div class="text-end flex-shrink-0">
          ${window.ApiSentinel.statusPill(api.status)}
          <div class="text-secondary-as mt-1" style="font-size:0.72rem;">Uptime ${window.ApiSentinel.escapeHtml(api.uptime)}</div>
        </div>
      </div>
    `).join('');
  }

  function renderActivityChart(rangeKey) {
    const canvas = document.getElementById('testActivityChart');
    if (!canvas || typeof window.Chart === 'undefined') return;

    const dataset = ACTIVITY_DATASETS[rangeKey] || ACTIVITY_DATASETS['7d'];
    if (activityChart) {
      activityChart.destroy();
    }

    activityChart = new window.Chart(canvas.getContext('2d'), {
      type: 'bar',
      data: {
        labels: dataset.labels,
        datasets: [
          {
            label: 'Successful Tests',
            data: dataset.passed,
            backgroundColor: '#36A879',
            borderRadius: 5,
            barPercentage: 0.65
          },
          {
            label: 'Failed Tests',
            data: dataset.failed,
            backgroundColor: '#DC5353',
            borderRadius: 5,
            barPercentage: 0.65
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'top',
            align: 'end',
            labels: {
              boxWidth: 10,
              usePointStyle: true,
              pointStyle: 'circle',
              color: '#172B24',
              font: { size: 12 }
            }
          }
        },
        scales: {
          x: {
            stacked: true,
            grid: { display: false },
            ticks: { color: '#718078', font: { size: 11 } }
          },
          y: {
            stacked: true,
            beginAtZero: true,
            grid: { color: '#EEF2EF' },
            ticks: { color: '#718078', font: { size: 11 } }
          }
        }
      }
    });
  }

  function renderSuccessRateChart(store) {
    const canvas = document.getElementById('successRateChart');
    if (!canvas || typeof window.Chart === 'undefined') return;

    const passed = 1178 + store.executions.filter((e) => e.status === 'passed').length;
    const failed = 46 + store.executions.filter((e) => e.status === 'failed').length;
    const warnings = 22;

    if (successRateChart) {
      successRateChart.destroy();
    }

    successRateChart = new window.Chart(canvas.getContext('2d'), {
      type: 'doughnut',
      data: {
        labels: ['Passed', 'Failed', 'Slow / Warning'],
        datasets: [
          {
            data: [passed, failed, warnings],
            backgroundColor: ['#1F6B50', '#DC5353', '#E5A23B'],
            borderWidth: 2,
            borderColor: '#FFFFFF'
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        cutout: '70%',
        plugins: {
          legend: {
            position: 'bottom',
            labels: {
              padding: 14,
              boxWidth: 10,
              usePointStyle: true,
              pointStyle: 'circle',
              color: '#172B24',
              font: { size: 12 }
            }
          }
        }
      }
    });
  }

  document.addEventListener('DOMContentLoaded', initDashboard);
})(window, document);
