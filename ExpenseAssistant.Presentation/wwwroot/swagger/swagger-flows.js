window.__flowsCache = window.__flowsCache || { groups: [] };

function getStoredFlows() {
    if (window.__flowsCache && typeof window.__flowsCache === 'object') {
        return window.__flowsCache;
    }
    return { groups: [] };
}

function saveStoredFlows(flows) {
    try { localStorage.setItem('swagger_flows', JSON.stringify(flows)); } catch (_) {}
}

async function ensureServerFlowsLoaded() {
    try {
        await fetchFlowsFromServer();
    } catch (_) {}
}

async function fetchFlowsFromServer() {
    try {
        const res = await fetch('/api/helper/flows', { cache: 'no-store' });
        if (res.ok) {
            const data = await res.json();
            const payload = (data && data.result) ? data.result : data;
            const json = (payload && payload.groups) ? payload : { groups: [] };
            window.__flowsCache = json;
            return window.__flowsCache;
        }
    } catch (_) {}
    window.__flowsCache = window.__flowsCache || { groups: [] };
    return window.__flowsCache;
}

async function saveFlowsToServer(flows) {
    try {
        const res = await fetch('/api/helper/flows/save', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(flows)
        });
        if (!res.ok) throw new Error('Server rejected');
        window.__flowsCache = flows;
    } catch (e) {
        // Silent fail
    }
}

function injectFlowsViewer() {
    if (document.getElementById('flows-viewer-panel')) return;
    const infoSection = document.querySelector('.info') || document.querySelector('.swagger-ui .info');
    if (!infoSection) return;

    const panel = document.createElement('div');
    panel.id = 'flows-viewer-panel';
    panel.style.cssText = 'margin: 16px 0; border: 1px solid #e9ecef; border-radius: 8px; overflow: hidden; background: #fff;';

    const header = document.createElement('div');
    header.style.cssText = 'display:flex; align-items:center; justify-content:space-between; padding: 12px 16px; background:#f8f9fa; user-select:none; cursor:pointer;';
    const titleWrap = document.createElement('div');
    titleWrap.style.cssText = 'display:flex; align-items:center; gap:8px; font-weight:700; color:#2c3e50;';
    titleWrap.innerHTML = '🧭 API Flows';

    const controls = document.createElement('div');
    controls.style.cssText = 'display:flex; gap:8px; align-items:center;';

    const groupSelect = document.createElement('select');
    groupSelect.id = 'flows-group-select';
    groupSelect.style.cssText = 'padding:6px 10px; border:1px solid #d0d7de; border-radius:6px;';

    const toggleBtn = document.createElement('button');
    toggleBtn.id = 'flows-toggle';
    toggleBtn.textContent = '▼';
    toggleBtn.title = 'Collapse/Expand';
    toggleBtn.style.cssText = 'padding:6px 10px; border:1px solid #d0d7de; background:#fff; border-radius:6px; cursor:pointer;';

    controls.appendChild(groupSelect);
    controls.appendChild(toggleBtn);
    header.appendChild(titleWrap);
    header.appendChild(controls);

    const body = document.createElement('div');
    body.id = 'flows-viewer-body';
    body.style.cssText = 'padding: 16px; color: #2c3e50;';

    panel.appendChild(header);
    panel.appendChild(body);
    infoSection.appendChild(panel);

    function applyCollapsedState(collapsed) {
        body.style.display = collapsed ? 'none' : 'block';
        toggleBtn.textContent = collapsed ? '▲' : '▼';
        try { localStorage.setItem('api_flows_collapsed', String(collapsed)); } catch (_) {}
    }

    const savedCollapsed = (localStorage.getItem('api_flows_collapsed') === 'true');
    applyCollapsedState(savedCollapsed);

    toggleBtn.onclick = (e) => {
        e.stopPropagation();
        applyCollapsedState(body.style.display !== 'none');
    };
    titleWrap.onclick = (e) => {
        e.stopPropagation();
        applyCollapsedState(body.style.display !== 'none');
    };

    function renderGroupsDropdown() {
        const store = getStoredFlows();
        groupSelect.innerHTML = '';
        const defaultOption = document.createElement('option');
        defaultOption.value = '';
        defaultOption.textContent = '-- Select Group --';
        groupSelect.appendChild(defaultOption);
        store.groups.forEach((g, idx) => {
            const opt = document.createElement('option');
            opt.value = String(idx);
            opt.textContent = g.name || `Group ${idx+1}`;
            groupSelect.appendChild(opt);
        });
    }

    function renderGroupSteps(groupIndex) {
        body.innerHTML = '';
        const store = getStoredFlows();
        const group = store.groups[Number(groupIndex)];
        if (!group) {
            body.innerHTML = '<div style="color:#6c757d;">No group selected.</div>';
            return;
        }
        if (!Array.isArray(group.steps) || group.steps.length === 0) {
            body.innerHTML = '<div style="color:#6c757d;">No steps in this group yet.</div>';
            return;
        }

        const wrap = document.createElement('div');
        wrap.style.cssText = 'display:flex; flex-direction:column; gap:12px;';
        group.steps.forEach((step, idx) => {
            const card = document.createElement('div');
            card.style.cssText = 'border:1px solid #e9ecef; border-radius:10px; padding:12px; box-shadow: 0 1px 2px rgba(0,0,0,0.03);';
            const title = document.createElement('div');
            title.style.cssText = 'font-weight:700; color:#2c3e50; margin-bottom:6px;';
            title.textContent = `${idx+1}. ${step.label || 'Untitled Step'}`;
            const url = document.createElement('div');
            url.style.cssText = 'font-family: monospace; font-size:12px; background:#f6f8fa; border:1px solid #e9ecef; border-radius:6px; padding:8px; color:#0d6efd; word-break:break-all;';
            url.textContent = step.url || '';
            card.appendChild(title);
            card.appendChild(url);
            if (step.note) {
                const note = document.createElement('div');
                note.style.cssText = 'margin-top:8px; font-size:12px; color:#495057; background:#fff; border-left:3px solid #6c757d; padding:8px 10px; white-space:pre-wrap;';
                note.textContent = step.note;
                card.appendChild(note);
            }
            wrap.appendChild(card);
        });
        body.appendChild(wrap);
    }

    (async () => {
        await ensureServerFlowsLoaded();
        renderGroupsDropdown();
        groupSelect.onchange = () => { applyCollapsedState(false); renderGroupSteps(groupSelect.value); };
    })();
}

function injectFlowsBubble() {
    if (document.getElementById('flows-bubble')) return;
    const container = document.getElementById('ai-container');
    if (!container) return;

    const bubble = document.createElement('div');
    bubble.id = 'flows-bubble';
    bubble.style.cssText = 'position:absolute; bottom:90px; right:0;';

    const btn = document.createElement('button');
    btn.textContent = '🧭';
    btn.style.cssText = 'width: 65px; height: 65px; background: #ffffff; border-radius: 50%; cursor: pointer; display: flex; align-items: center; justify-content: center; box-shadow: 0 8px 32px rgba(0, 0, 0, 0.12), 0 2px 8px rgba(0, 0, 0, 0.08), 0 0 0 1px rgba(0,0,0,0.05); border: 2px solid rgba(0,0,0,0.05); font-size: 22px;';

    const panel = document.createElement('div');
    panel.id = 'flows-builder-panel';
    panel.style.cssText = 'display:none; position:absolute; bottom:0px; right:0; width:380px; max-height: 550px; overflow:auto; background:#fff; border:1px solid #e9ecef; border-radius:12px; padding:16px; box-shadow: 0 20px 60px rgba(0,0,0,0.15), 0 8px 24px rgba(0,0,0,0.1)';

    panel.innerHTML = `
        <div style="display:flex; align-items:center; justify-content:space-between; margin-bottom:10px;">
            <div style="font-weight:700; color:#2c3e50;">Group & Steps</div>
            <button id="flows-close" style="width:28px;height:28px;border:1px solid #dee2e6;border-radius:50%;background:#f8f9fa;cursor:pointer;">✕</button>
        </div>
        <div style="display:flex; gap:8px; margin-bottom:10px;">
            <input id="group-name" placeholder="Group name (e.g. Auth)" style="flex:1; padding:8px 10px; border:1px solid #d0d7de; border-radius:6px;"/>
            <button id="create-group" style="padding:8px 10px; border:1px solid #d0d7de; background:#fff; border-radius:6px; cursor:pointer;">Create Group</button>
        </div>
        <div style="display:flex; gap:8px; margin-bottom:10px;">
            <select id="group-select" style="flex:1; padding:8px 10px; border:1px solid #d0d7de; border-radius:6px;"></select>
        </div>
        <div id="steps-builder" style="border:1px dashed #d0d7de; border-radius:8px; padding:10px;">
            <div style="font-weight:600; margin-bottom:8px;">Add Step</div>
            <div style="display:flex; gap:8px; margin-bottom:8px;">
                <input id="step-label" placeholder="Step label (e.g. Register)" style="flex:1; padding:8px 10px; border:1px solid #d0d7de; border-radius:6px;"/>
            </div>
            <div style="display:flex; gap:8px; margin-bottom:8px;">
                <input id="step-url" placeholder="API URL (e.g. https://localhost:7263/api/auth/register)" style="flex:1; padding:8px 10px; border:1px solid #d0d7de; border-radius:6px;"/>
            </div>
            <div style="display:flex; gap:8px; margin-bottom:8px;">
                <textarea id="step-note" placeholder="Note (optional)" style="flex:1; padding:8px 10px; border:1px solid #d0d7de; border-radius:6px; min-height:70px;"></textarea>
            </div>
            <div style="display:flex; gap:8px; margin-bottom:8px;">
                <button id="add-step" style="padding:8px 10px; border:1px solid #d0d7de; background:#fff; border-radius:6px; cursor:pointer;">Add Step</button>
            </div>
            <div id="steps-list" style="display:flex; flex-direction:column; gap:6px;"></div>
            <div style="display:flex; gap:8px; margin-top:10px;">
                <button id="save-steps" style="flex:1; padding:8px 10px; border:1px solid #28a745; color:#28a745; background:#fff; border-radius:6px; cursor:pointer;">Save Group Steps</button>
            </div>
        </div>
    `;

    bubble.appendChild(btn);
    bubble.appendChild(panel);
    container.appendChild(bubble);

    function refreshGroupDropdown() {
        const store = getStoredFlows();
        const sel = panel.querySelector('#group-select');
        sel.innerHTML = '';
        const def = document.createElement('option');
        def.value = '';
        def.textContent = '-- Group --';
        sel.appendChild(def);
        store.groups.forEach((g, idx) => {
            const opt = document.createElement('option');
            opt.value = String(idx);
            opt.textContent = g.name || `Group ${idx+1}`;
            sel.appendChild(opt);
        });
    }

    function rerenderViewerIfPresent() {
        const groupSelect = document.getElementById('flows-group-select');
        if (groupSelect) {
            const evt = new Event('change');
            groupSelect.dispatchEvent(evt);
        }
    }

    function renderStepsList(groupIdx) {
        const store = getStoredFlows();
        const group = store.groups[Number(groupIdx)];
        const list = panel.querySelector('#steps-list');
        list.innerHTML = '';
        if (!group || !Array.isArray(group.steps)) return;
        group.steps.forEach((s, idx) => {
            const row = document.createElement('div');
            row.style.cssText = 'display:flex; flex-direction:column; gap:4px; padding:8px; border:1px solid #e9ecef; border-radius:6px;';
            const line = document.createElement('div');
            line.style.cssText = 'display:flex; align-items:center; gap:8px;';
            const label = document.createElement('div');
            label.style.cssText = 'flex:1;';
            label.textContent = `${idx+1}. ${s.label} - ${s.url}`;
            const del = document.createElement('button');
            del.textContent = '✕';
            del.style.cssText = 'width:28px;height:28px;border:1px solid #dee2e6;border-radius:50%;background:#f8f9fa;cursor:pointer;';
            del.onclick = () => {
                group.steps.splice(idx,1);
                saveStoredFlows(store);
                renderStepsList(groupIdx);
                rerenderViewerIfPresent();
            };
            line.appendChild(label);
            line.appendChild(del);
            row.appendChild(line);
            if (s.note) {
                const note = document.createElement('div');
                note.style.cssText = 'color:#6c757d; font-size:12px; white-space:pre-wrap;';
                note.textContent = s.note;
                row.appendChild(note);
            }
            list.appendChild(row);
        });
    }

    btn.onclick = () => {
        const willOpen = panel.style.display === 'none' || panel.style.display === '';
        panel.style.display = willOpen ? 'block' : 'none';
        btn.style.display = willOpen ? 'none' : 'flex';
    };
    panel.querySelector('#flows-close').onclick = () => {
        panel.style.display = 'none';
        btn.style.display = 'flex';
    };

    panel.querySelector('#create-group').onclick = async () => {
        const name = String(panel.querySelector('#group-name').value || '').trim();
        if (!name) { alert('Enter group name'); return; }
        const store = getStoredFlows();
        store.groups.push({ name, steps: [] });
        saveStoredFlows(store);
        await saveFlowsToServer(store);
        panel.querySelector('#group-name').value = '';
        refreshGroupDropdown();
        rerenderViewerIfPresent();
    };

    panel.querySelector('#group-select').onchange = (e) => {
        const idx = e.target.value;
        renderStepsList(idx);
    };

    panel.querySelector('#add-step').onclick = async () => {
        const sel = panel.querySelector('#group-select');
        const idx = Number(sel.value);
        if (!sel.value) { alert('Select a group'); return; }
        const label = String(panel.querySelector('#step-label').value || '').trim();
        const url = String(panel.querySelector('#step-url').value || '').trim();
        const note = String(panel.querySelector('#step-note').value || '').trim();
        if (!label || !url) { alert('Enter step label and URL'); return; }
        const store = getStoredFlows();
        const group = store.groups[idx];
        group.steps = group.steps || [];
        group.steps.push({ label, url, note });
        saveStoredFlows(store);
        await saveFlowsToServer(store);
        panel.querySelector('#step-label').value = '';
        panel.querySelector('#step-url').value = '';
        panel.querySelector('#step-note').value = '';
        renderStepsList(idx);
        rerenderViewerIfPresent();
    };

    panel.querySelector('#save-steps').onclick = async () => {
        const sel = panel.querySelector('#group-select');
        if (!sel || !sel.value) { alert('Select a group'); return; }
        const store = getStoredFlows();
        try {
            saveStoredFlows(store);
            await saveFlowsToServer(store);
            window.location.reload();
        } catch (_) {
            window.location.reload();
        }
    };

    (async () => {
        await ensureServerFlowsLoaded();
        await fetchFlowsFromServer();
        refreshGroupDropdown();
    })();
}

