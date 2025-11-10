function injectGlobalSearchFilter() {
    if (document.getElementById('global-api-filter')) return;

    const infoSection = document.querySelector('.info') || document.querySelector('.swagger-ui .info');
    if (!infoSection) return;
    
    const lastInfoElement = infoSection.lastElementChild;

    const filterContainer = document.createElement('div');
    filterContainer.id = 'global-api-filter';
    filterContainer.style.cssText = `
        display: flex;
        gap: 12px;
        align-items: center;
        margin: 20px 0;
        padding: 16px;
        background: #f8f9fa;
        border: 1px solid #e9ecef;
        border-radius: 8px;
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        position: relative;
        z-index: 10;
        pointer-events: auto;
    `;

    const searchBox = document.createElement('div');
    searchBox.style.cssText = 'display: flex; align-items: center; gap: 8px;';

    const searchIcon = document.createElement('span');
    searchIcon.textContent = '🔍';
    searchIcon.style.cssText = 'font-size: 16px;';

    const input = document.createElement('input');
    input.type = 'text';
    input.placeholder = 'Tìm kiếm API theo path...';
    input.style.cssText = `
        padding: 8px 12px;
        border: 1px solid #d0d7de;
        border-radius: 6px;
        min-width: 300px;
        font-size: 14px;
    `;

    const select = document.createElement('select');
    select.style.cssText = `
        padding: 8px 12px;
        border: 1px solid #d0d7de;
        border-radius: 6px;
        font-size: 14px;
        background: white;
    `;
    ['ALL', 'GET', 'POST', 'PUT', 'PATCH', 'DELETE'].forEach(m => {
        const o = document.createElement('option');
        o.value = m;
        o.textContent = m;
        select.appendChild(o);
    });

    const clearBtn = document.createElement('button');
    clearBtn.textContent = 'Xóa bộ lọc';
    clearBtn.style.cssText = `
        padding: 8px 16px;
        border: 1px solid #d0d7de;
        background: #fff;
        border-radius: 6px;
        cursor: pointer;
        font-size: 14px;
        transition: all 0.2s;
    `;
    clearBtn.addEventListener('mouseenter', () => {
        clearBtn.style.background = '#f8f9fa';
    });
    clearBtn.addEventListener('mouseleave', () => {
        clearBtn.style.background = '#fff';
    });

    const applyFilter = () => {
        const q = (input.value || '').toLowerCase().trim();
        const method = select.value;
        const blocks = document.querySelectorAll('.opblock');
        let visibleCount = 0;

        blocks.forEach(b => {
            const summary = b.querySelector('.opblock-summary');
            const pathEl = summary ? summary.querySelector('.opblock-summary-path') : null;
            const methodEl = summary ? summary.querySelector('span.opblock-summary-method') : null;
            const pathTxt = (pathEl ? pathEl.textContent : '').toLowerCase();
            const methodTxt = (methodEl ? methodEl.textContent : '').toUpperCase();
            const matchesText = !q || pathTxt.includes(q);
            const matchesMethod = method === 'ALL' || methodTxt === method;
            const shouldShow = matchesText && matchesMethod;

            b.style.display = shouldShow ? '' : 'none';
            if (shouldShow) visibleCount++;
        });

        const resultInfo = document.getElementById('filter-result-info');
        if (resultInfo) {
            resultInfo.textContent = `Hiển thị ${visibleCount} API${visibleCount !== 1 ? 's' : ''}`;
        }
    };

    input.addEventListener('input', (e) => {
        e.stopPropagation();
        applyFilter();
    });
    
    select.addEventListener('change', (e) => {
        e.stopPropagation();
        applyFilter();
    });
    
    clearBtn.addEventListener('click', (e) => {
        e.preventDefault();
        e.stopPropagation();
        input.value = '';
        select.value = 'ALL';
        applyFilter();
    });

    searchBox.appendChild(searchIcon);
    searchBox.appendChild(input);
    searchBox.appendChild(select);
    searchBox.appendChild(clearBtn);

    const resultInfo = document.createElement('div');
    resultInfo.id = 'filter-result-info';
    resultInfo.style.cssText = 'font-size: 14px; color: #666; margin-left: auto;';

    filterContainer.appendChild(searchBox);
    filterContainer.appendChild(resultInfo);

    filterContainer.addEventListener('click', (e) => {
        e.stopPropagation();
    });
    
    filterContainer.addEventListener('mousedown', (e) => {
        e.stopPropagation();
    });

    if (lastInfoElement) {
        lastInfoElement.parentNode.insertBefore(filterContainer, lastInfoElement.nextSibling);
    } else {
        infoSection.appendChild(filterContainer);
    }

    setTimeout(applyFilter, 100);
}

