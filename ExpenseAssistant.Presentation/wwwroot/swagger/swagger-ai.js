function injectAiBubble() {
    if (document.getElementById('ai-container')) return;

    const container = document.createElement('div');
    container.id = 'ai-container';
    container.style.cssText = `
        position: fixed;
        bottom: 20px;
        right: 20px;
        z-index: 1000;
    `;

    const bubble = document.createElement('div');
    bubble.id = 'ai-bubble';
    bubble.style.cssText = `
        width: 65px;
        height: 65px;
        background: #ffffff;
        border-radius: 50%;
        cursor: pointer;
        display: flex;
        align-items: center;
        justify-content: center;
        box-shadow: 0 8px 32px rgba(0, 0, 0, 0.12), 
                    0 2px 8px rgba(0, 0, 0, 0.08),
                    0 0 0 1px rgba(0, 0, 0, 0.05);
        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
        font-size: 28px;
        position: relative;
        border: 2px solid rgba(102, 126, 234, 0.1);
    `;
    bubble.innerHTML = '🧠';

    const chatBox = document.createElement('div');
    chatBox.id = 'ai-chatbox';
    chatBox.style.cssText = `
        display: none;
        background: #ffffff;
        border-radius: 16px;
        padding: 28px;
        width: 350px;
        max-height: 600px;
        overflow-y: auto;
        box-shadow: 0 20px 60px rgba(0, 0, 0, 0.15), 
                    0 8px 24px rgba(0, 0, 0, 0.1),
                    0 0 0 1px rgba(0, 0, 0, 0.05);
        position: absolute;
        bottom: 0;
        right: 0;
        border: 1px solid rgba(0, 0, 0, 0.08);
        backdrop-filter: blur(10px);
    `;

    chatBox.innerHTML = `
        <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 24px; padding-bottom: 16px; border-bottom: 1px solid rgba(0, 0, 0, 0.08);">
            <div style="display: flex; align-items: center; gap: 10px;">
                <div style="
                    width: 40px;
                    height: 40px;
                    background: linear-gradient(135deg,rgb(255, 255, 255) 0%,rgb(255, 255, 255) 100%);
                    border-radius: 50%;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    font-size: 20px;
                    box-shadow: 0 4px 12px rgba(102, 126, 234, 0.3);
                ">🧠</div>
                <div>
                    <h3 style="margin: 0; font-size: 20px; color: #2c3e50; font-weight: 700;">AI Data Generator</h3>
                </div>
            </div>
            <button id="ai-close-btn" style="
                width: 36px;
                height: 36px;
                background: #f8f9fa;
                border: 1px solid #dee2e6;
                border-radius: 50%;
                cursor: pointer;
                display: flex;
                align-items: center;
                justify-content: center;
                font-size: 16px;
                color: #6c757d;
                transition: all 0.3s ease;
                box-shadow: 0 2px 4px rgba(0,0,0,0.05);
            " title="Close">✕</button>
        </div>
        
        <div style="display: flex; flex-direction: column; gap: 16px;">
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 8px;">
                <label style="font-weight: 600; color: #2c3e50; font-size: 14px;">
                    📝 Paste Example Value JSON:
                </label>
                <button id="paste-btn" style="
                    padding: 6px 12px;
                    background: #f8f9fa;
                    border: 1px solid #dee2e6;
                    border-radius: 6px;
                    cursor: pointer;
                    font-size: 12px;
                    color: #495057;
                    transition: all 0.2s ease;
                " title="Click to paste from clipboard">📋 Paste</button>
            </div>
            <div id="example-input" contenteditable="true" style="
                min-height: 140px;
                padding: 16px;
                border: 2px solid #e9ecef;
                border-radius: 12px;
                font-family: 'SF Mono', Monaco, 'Cascadia Code', 'Roboto Mono', Consolas, 'Courier New', monospace;
                font-size: 13px;
                background: #ffffff;
                transition: all 0.3s ease;
                box-shadow: inset 0 2px 4px rgba(0,0,0,0.05);
                outline: none;
                cursor: text;
                user-select: text !important;
                -webkit-user-select: text !important;
                -moz-user-select: text !important;
                -ms-user-select: text !important;
                pointer-events: auto !important;
                position: relative;
                z-index: 1001;
                white-space: pre-wrap;
                word-wrap: break-word;
            " data-placeholder="Paste your Example Value JSON here..."></div>
            
            <button id="generate-data" style="
                padding: 14px 20px;
                background: linear-gradient(135deg,rgb(213, 214, 213) 0%,rgb(205, 211, 209) 100%);
                color: black;
                border: none;
                border-radius: 12px;
                cursor: pointer;
                font-size: 15px;
                font-weight: 700;
                transition: all 0.3s ease;
                box-shadow: 0 4px 12px rgba(211, 211, 211, 0.3);
                display: flex;
                align-items: center;
                justify-content: center;
                gap: 8px;
            ">🚀 Generate Sample Data</button>
        </div>
        
        <div id="result-area" style="display: none; margin-top: 20px; padding-top: 20px; border-top: 1px solid rgba(40, 167, 69, 0.2);">
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px;">
                <label style="font-weight: 700; color: #2c3e50; font-size: 15px; display: flex; align-items: center; gap: 8px;">
                    <span>✨</span> Generated Sample Data:
                </label>
                <button id="copy-result" style="
                    padding: 8px 16px;
                    background: linear-gradient(135deg, #0066cc 0%, #0056b3 100%);
                    color: white;
                    border: none;
                    border-radius: 8px;
                    cursor: pointer;
                    font-size: 12px;
                    font-weight: 600;
                    transition: all 0.3s ease;
                    box-shadow: 0 2px 8px rgba(0, 102, 204, 0.3);
                    display: flex;
                    align-items: center;
                    gap: 6px;
                ">📋 Copy</button>
            </div>
            <textarea id="result-output" readonly style="
                width: 100%;
                min-height: 160px;
                padding: 16px;
                border: 2px solid #28a745;
                border-radius: 12px;
                font-family: 'SF Mono', Monaco, 'Cascadia Code', 'Roboto Mono', Consolas, 'Courier New', monospace;
                font-size: 13px;
                background: linear-gradient(135deg, #f8fff9 0%, #e8f5e8 100%);
                box-sizing: border-box;
                box-shadow: inset 0 2px 4px rgba(40, 167, 69, 0.1);
            "></textarea>
        </div>
    `;

    container.appendChild(bubble);
    container.appendChild(chatBox);
    document.body.appendChild(container);

    bubble.addEventListener('mouseenter', () => {
        bubble.style.transform = 'scale(1.15) rotate(5deg)';
        bubble.style.boxShadow = '0 12px 40px rgba(0, 0, 0, 0.15), 0 4px 16px rgba(0, 0, 0, 0.1), 0 0 0 4px rgba(102, 126, 234, 0.1)';
        bubble.style.borderColor = 'rgba(102, 126, 234, 0.3)';
    });

    bubble.addEventListener('mouseleave', () => {
        bubble.style.transform = 'scale(1) rotate(0deg)';
        bubble.style.boxShadow = '0 8px 32px rgba(0, 0, 0, 0.12), 0 2px 8px rgba(0, 0, 0, 0.08), 0 0 0 1px rgba(0, 0, 0, 0.05)';
        bubble.style.borderColor = 'rgba(102, 126, 234, 0.1)';
    });

    bubble.addEventListener('click', () => {
        bubble.style.display = 'none';
        chatBox.style.display = 'block';
    });

    const closeBtn = document.getElementById('ai-close-btn');
    closeBtn.addEventListener('mouseenter', () => {
        closeBtn.style.background = '#e9ecef';
        closeBtn.style.borderColor = '#adb5bd';
        closeBtn.style.transform = 'scale(1.1)';
        closeBtn.style.boxShadow = '0 4px 8px rgba(0,0,0,0.15)';
    });
    closeBtn.addEventListener('mouseleave', () => {
        closeBtn.style.background = '#f8f9fa';
        closeBtn.style.borderColor = '#dee2e6';
        closeBtn.style.transform = 'scale(1)';
        closeBtn.style.boxShadow = '0 2px 4px rgba(0,0,0,0.05)';
    });

    closeBtn.addEventListener('click', () => {
        chatBox.style.display = 'none';
        bubble.style.display = 'flex';
        inputDiv.textContent = '';
        updatePlaceholder();
        document.getElementById('result-area').style.display = 'none';
    });

    const inputDiv = document.getElementById('example-input');
    
    function updatePlaceholder() {
        if (inputDiv.textContent.trim() === '') {
            inputDiv.textContent = inputDiv.getAttribute('data-placeholder');
            inputDiv.style.color = '#6c757d';
            inputDiv.style.fontStyle = 'italic';
        } else {
            inputDiv.style.color = '#2c3e50';
            inputDiv.style.fontStyle = 'normal';
        }
    }
    
    updatePlaceholder();
    
    inputDiv.addEventListener('click', () => {
        if (inputDiv.textContent === inputDiv.getAttribute('data-placeholder')) {
            inputDiv.textContent = '';
            inputDiv.style.color = '#2c3e50';
            inputDiv.style.fontStyle = 'normal';
        }
        inputDiv.focus();
    });
    
    inputDiv.addEventListener('focus', () => {
        inputDiv.style.borderColor = '#667eea';
        inputDiv.style.boxShadow = '0 0 0 3px rgba(102, 126, 234, 0.1)';
        inputDiv.style.zIndex = '1002';
    });
    
    inputDiv.addEventListener('blur', () => {
        inputDiv.style.borderColor = '#e9ecef';
        inputDiv.style.boxShadow = 'inset 0 2px 4px rgba(0,0,0,0.05)';
        inputDiv.style.zIndex = '1001';
        updatePlaceholder();
    });

    inputDiv.addEventListener('paste', (e) => {
        e.stopPropagation();
        setTimeout(() => {
            inputDiv.style.borderColor = '#28a745';
            inputDiv.style.color = '#2c3e50';
            inputDiv.style.fontStyle = 'normal';
            setTimeout(() => {
                inputDiv.style.borderColor = '#e9ecef';
            }, 1000);
        }, 100);
    });

    inputDiv.addEventListener('keydown', (e) => {
        if (e.ctrlKey && e.key === 'v') {
            e.stopPropagation();
        }
    });

    inputDiv.addEventListener('input', () => {
        if (inputDiv.textContent.trim() !== '') {
            inputDiv.style.color = '#2c3e50';
            inputDiv.style.fontStyle = 'normal';
        }
    });

    const pasteBtn = document.getElementById('paste-btn');
    pasteBtn.addEventListener('click', async () => {
        try {
            const text = await navigator.clipboard.readText();
            inputDiv.textContent = text;
            inputDiv.style.color = '#2c3e50';
            inputDiv.style.fontStyle = 'normal';
            inputDiv.focus();
            inputDiv.style.borderColor = '#28a745';
            setTimeout(() => {
                inputDiv.style.borderColor = '#e9ecef';
            }, 1000);
        } catch (err) {
            inputDiv.focus();
            alert('Không thể đọc clipboard. Vui lòng sử dụng Ctrl+V để paste.');
        }
    });

    pasteBtn.addEventListener('mouseenter', () => {
        pasteBtn.style.background = '#e9ecef';
        pasteBtn.style.borderColor = '#adb5bd';
    });

    pasteBtn.addEventListener('mouseleave', () => {
        pasteBtn.style.background = '#f8f9fa';
        pasteBtn.style.borderColor = '#dee2e6';
    });

    document.getElementById('generate-data').onclick = async () => {
        const input = inputDiv.textContent.trim();
        if (!input || input === inputDiv.getAttribute('data-placeholder')) {
            alert('Vui lòng paste Example Value vào ô trên!');
            return;
        }

        const btn = document.getElementById('generate-data');
        const originalText = btn.innerHTML;
        btn.innerHTML = '⏳ Đang tạo dữ liệu...';
        btn.disabled = true;

        try {
            let schema;
            try {
                schema = JSON.parse(input);
            } catch (e) {
                throw new Error('Example Value không phải là JSON hợp lệ!');
            }

            const response = await fetch('/api/helper/ai/generate-body', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    path: 'sample-data',
                    method: 'POST',
                    schema: schema,
                    instructions: 'Generate realistic sample data based on the provided schema. Use Vietnamese names and realistic values where appropriate.'
                })
            });
            
            const data = await response.json();
            
            if (!response.ok) {
                throw new Error(data?.message || `API Error: ${response.status}`);
            }

            const resultArea = document.getElementById('result-area');
            const resultOutput = document.getElementById('result-output');

            let jsonResult = '';
            
            if (data?.result) {
                const result = data.result;
                if (result?.json) {
                    jsonResult = JSON.stringify(result.json, null, 2);
                } else if (result?.raw) {
                    try {
                        const parsedRaw = JSON.parse(result.raw);
                        jsonResult = JSON.stringify(parsedRaw, null, 2);
                    } catch (e) {
                        jsonResult = result.raw;
                    }
                } else if (typeof result === 'object') {
                    jsonResult = JSON.stringify(result, null, 2);
                } else {
                    jsonResult = result;
                }
            } else if (data?.message) {
                jsonResult = data.message;
            } else if (typeof data === 'object' && data !== null) {
                jsonResult = JSON.stringify(data, null, 2);
            } else if (typeof data === 'string') {
                try {
                    const parsed = JSON.parse(data);
                    jsonResult = JSON.stringify(parsed, null, 2);
                } catch (e) {
                    jsonResult = data;
                }
            } else {
                jsonResult = JSON.stringify(data, null, 2);
            }
            
            resultOutput.value = jsonResult;
            resultArea.style.display = 'block';

            document.getElementById('copy-result').onclick = () => {
                navigator.clipboard.writeText(jsonResult);
                const copyBtn = document.getElementById('copy-result');
                const originalCopyText = copyBtn.innerHTML;
                copyBtn.innerHTML = '✅ Copied!';
                setTimeout(() => {
                    copyBtn.innerHTML = originalCopyText;
                }, 2000);
            };

        } catch (e) {
            alert('Lỗi: ' + (e?.message || e));
        } finally {
            btn.innerHTML = originalText;
            btn.disabled = false;
        }
    };
}

