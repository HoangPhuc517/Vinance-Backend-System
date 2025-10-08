window.onload = function () {
    console.log('Window loaded, initializing Swagger UI...');
    const ui = SwaggerUIBundle({
        url: "/swagger/v1/swagger.json",
        dom_id: '#swagger-ui',
        presets: [SwaggerUIBundle.presets.apis],
        displayRequestDuration: true,
        layout: "BaseLayout",
        requestInterceptor: function (req) {
            try {
                window.__swaggerTimingByUrl = window.__swaggerTimingByUrl || {};
                const key = (req && req.url) ? String(req.url) : 'unknown';
                window.__swaggerTimingByUrl[key] = performance.now();
            } catch (_) { }
            return req;
        },
        responseInterceptor: function (res) {
            try {
                const key = res && res.url ? String(res.url) : 'unknown';
                if (window.__swaggerTimingByUrl && key in window.__swaggerTimingByUrl) {
                    const start = window.__swaggerTimingByUrl[key];
                    delete window.__swaggerTimingByUrl[key];
                    const duration = Math.max(0, performance.now() - start);
                }
            } catch (_) { }
            return res;
        },
        onComplete: function () {
            try {
                console.log('Swagger UI onComplete called');
                // Add delay to ensure DOM is fully rendered
                setTimeout(() => {
                    console.log('Adding Quick Login button after delay...');
                    addQuickLoginButton();
                }, 1000);
                
                // Retry after 3 seconds if not successful
                setTimeout(() => {
                    if (!document.getElementById('quick-login-btn')) {
                        console.log('Retrying Quick Login button creation...');
                        addQuickLoginButton();
                    }
                }, 3000);
                
                injectGlobalSearchFilter();
                injectAiBubble();
                injectFlowsBubble();
                injectFlowsViewer();
                // Auto-apply token from storage (store RAW token, no prefix)
                const existingToken = localStorage.getItem('jwt_token');
                if (existingToken) {
                    try {
                        const raw = existingToken.replace(/^Bearer\s+/i, '');
                        ui.preauthorizeApiKey("Bearer", raw);
                        // Normalize storage to raw token
                        localStorage.setItem('jwt_token', raw);
                        setAuthorizeLoggedInUI();
                    } catch (_) {}
                }
            } catch (_) { }
        }
    });

    ui.initOAuth({
        clientId: "swagger-ui",
        clientSecret: "secret",
    });

    // Toggle Authorize button to logged-in state and wire up logout
    function setAuthorizeLoggedInUI() {
        const authorizeBtn = document.querySelector(".topbar .authorize, button.authorize");
        if (!authorizeBtn) return;
        try {
            // If logout button already exists, just ensure visibility states
            let logoutBtn = document.getElementById('swagger-logout-btn');
            if (!logoutBtn) {
                logoutBtn = document.createElement('button');
                logoutBtn.id = 'swagger-logout-btn';
                logoutBtn.textContent = 'Log Out';
                logoutBtn.style.cssText = 'margin-right: 8px; padding: 10px 20px; background: #dc3545; color: #fff; border: none; border-radius: 8px; cursor: pointer; font-size: 14px; font-weight: 600;';
                logoutBtn.addEventListener('click', (e) => {
                    e.preventDefault();
                    e.stopPropagation();
                    try {
                        localStorage.removeItem('jwt_token');
                        if (ui && ui.authActions && typeof ui.authActions.logout === 'function') {
                            ui.authActions.logout(['Bearer']);
                        }
                    } catch (_) {}
                    // Restore Authorize UI
                    resetAuthorizeUI();
                }, true);
                // Insert before the authorize button
                if (authorizeBtn.parentNode) {
                    authorizeBtn.parentNode.insertBefore(logoutBtn, authorizeBtn);
                }
            }
            // Hide original authorize while logged in
            authorizeBtn.style.display = 'none';
            logoutBtn.style.display = '';
        } catch (_) {}
    }

    function resetAuthorizeUI() {
        const authorizeBtn = document.querySelector(".topbar .authorize, button.authorize");
        const logoutBtn = document.getElementById('swagger-logout-btn');
        try {
            if (logoutBtn) {
                logoutBtn.style.display = 'none';
            }
            if (authorizeBtn) {
                authorizeBtn.style.display = '';
            }
        } catch (_) {}
    }

    // Close Swagger modal and overlays to avoid dark screen
    function closeAuthorizeModalFully() {
        try {
            const modalRoots = document.querySelectorAll('.modal-ux, [class*="modal"]');
            modalRoots.forEach(m => { if (m && m.parentNode) m.parentNode.removeChild(m); });
            const overlays = document.querySelectorAll('.overlay-ux, [class*="overlay"]');
            overlays.forEach(o => { if (o && o.parentNode) o.parentNode.removeChild(o); });
            const dialogs = document.querySelectorAll('.dialog-ux');
            dialogs.forEach(d => { if (d && d.parentNode) d.parentNode.removeChild(d); });
            document.body.classList.remove('swagger-ui__modal-open', 'modal-open');
            document.body.style.removeProperty('overflow');
            document.body.style.removeProperty('padding-right');
        } catch (_) {}
    }

    function overrideAuthorizeButton() {
        const btn = document.querySelector(".topbar .authorize, button.authorize");
        if (!btn || btn.dataset.customized === "true") {
            return;
        }
        btn.dataset.customized = "true";
        btn.addEventListener("click", function () {
            setTimeout(customizeSwaggerAuthModal, 0);
        }, true);
        
        // Add Quick Login button next to Authorize button
        addQuickLoginButton();
    }

    const observer = new MutationObserver(() => {
        const btn = document.querySelector(".topbar .authorize, button.authorize");
        if (btn && !btn.dataset.customized) {
            btn.dataset.customized = "true";
            btn.addEventListener("click", () => {
                setTimeout(customizeSwaggerAuthModal, 100);
            });
            // Add Quick Login button
            addQuickLoginButton();
        }
    });
    observer.observe(document.body, { childList: true, subtree: true });

    function addQuickLoginButton() {
        console.log('addQuickLoginButton called');
        // Check if Quick Login button already exists
        if (document.getElementById('quick-login-btn')) {
            console.log('Quick login button already exists');
            return;
        }

        // Try multiple selectors to find the topbar
        let topbar = document.querySelector('.topbar') || 
                    document.querySelector('.swagger-ui .topbar') || 
                    document.querySelector('.topbar-wrapper .topbar') ||
                    document.querySelector('.swagger-ui .topbar-wrapper') ||
                    document.querySelector('[class*="topbar"]');
        
        console.log('Topbar found:', topbar);
        
        if (!topbar) {
            console.log('Topbar not found, trying to find authorize button directly...');
            const authorizeBtn = document.querySelector('.authorize, .btn.authorize, button.authorize');
            console.log('Authorize button found:', authorizeBtn);
            if (authorizeBtn && authorizeBtn.parentNode) {
                topbar = authorizeBtn.parentNode;
                console.log('Using authorize button parent as topbar:', topbar);
            } else {
                console.log('No topbar or authorize button found, aborting...');
                return;
            }
        }

        // Create Quick Login button
        const quickLoginBtn = document.createElement('button');
        quickLoginBtn.id = 'quick-login-btn';
        quickLoginBtn.textContent = 'Quick Login';
        quickLoginBtn.style.cssText = `
            margin-right: 8px;
            padding: 10px 20px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            font-size: 14px;
            font-weight: 600;
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
            position: relative;
            overflow: hidden;
            min-width: 120px;
        `;

        // Hover effects
        quickLoginBtn._originalHoverEnter = () => {
            quickLoginBtn.style.transform = 'translateY(-2px) scale(1.02)';
            quickLoginBtn.style.boxShadow = '0 8px 25px rgba(102, 126, 234, 0.6)';
        };
        
        quickLoginBtn._originalHoverLeave = () => {
            quickLoginBtn.style.transform = 'translateY(0) scale(1)';
            quickLoginBtn.style.boxShadow = '0 4px 12px rgba(102, 126, 234, 0.4)';
        };
        
        quickLoginBtn.addEventListener('mouseenter', quickLoginBtn._originalHoverEnter);
        quickLoginBtn.addEventListener('mouseleave', quickLoginBtn._originalHoverLeave);

        // Create dropdown container
        const dropdown = document.createElement('div');
        dropdown.id = 'quick-login-dropdown';
        dropdown.style.cssText = `
            display: none;
            position: absolute;
            top: 100%;
            right: 0;
            background: white;
            border: 1px solid #e9ecef;
            border-radius: 12px;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.15), 0 8px 24px rgba(0, 0, 0, 0.1);
            z-index: 1000;
            min-width: 280px;
            margin-top: 8px;
            backdrop-filter: blur(10px);
            animation: slideDown 0.3s ease-out;
        `;

        // Predefined accounts
        const accounts = [
            {
                name: 'Admin Account',
                email: 'adminbe@example.com',
                password: 'String@123',
                role: 'Admin'
            },
            {
                name: 'Member Account',
                email: 'minh.tran2@example.com',
                password: 'String@123',
                role: 'Member'
            }
        ];

        // Add CSS animation
        const style = document.createElement('style');
        style.textContent = `
            @keyframes slideDown {
                from {
                    opacity: 0;
                    transform: translateY(-10px) scale(0.95);
                }
                to {
                    opacity: 1;
                    transform: translateY(0) scale(1);
                }
            }
        `;
        document.head.appendChild(style);

        // Create dropdown content
        dropdown.innerHTML = `
            <div style="padding: 20px;">
                <div style="font-weight: 700; color: #2c3e50; margin-bottom: 16px; font-size: 15px; text-align: center;">
                    🚀 Quick Login Accounts
                </div>
                ${accounts.map((account, index) => `
                    <div style="
                        padding: 14px;
                        border: 2px solid #e9ecef;
                        border-radius: 10px;
                        margin-bottom: 10px;
                        cursor: pointer;
                        transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
                        background: linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%);
                        position: relative;
                        overflow: hidden;
                    " class="account-option" data-email="${account.email}" data-password="${account.password}" data-role="${account.role}">
                        <div style="font-weight: 700; color: #2c3e50; font-size: 14px; margin-bottom: 6px; display: flex; align-items: center; gap: 8px;">
                            <span style="font-size: 16px;">${account.role === 'Admin' ? '👑' : '👤'}</span>
                            ${account.name}
                        </div>
                        <div style="color: #6c757d; font-size: 12px; margin-bottom: 4px; display: flex; align-items: center; gap: 6px;">
                            <span>📧</span>
                            ${account.email}
                        </div>
                        <div style="color: ${account.role === 'Admin' ? '#dc3545' : '#28a745'}; font-size: 12px; font-weight: 700; display: flex; align-items: center; gap: 6px;">
                            <span>🔐</span>
                            ${account.role} Account
                        </div>
                    </div>
                `).join('')}
                <div style="
                    margin-top: 12px;
                    padding: 8px;
                    background: #e3f2fd;
                    border-radius: 6px;
                    font-size: 12px;
                    color: #1976d2;
                    text-align: center;
                ">
                    💡 Click on any account to auto-login
                </div>
            </div>
        `;

        // Add hover effects to account options
        dropdown.addEventListener('mouseover', (e) => {
            if (e.target.closest('.account-option')) {
                const option = e.target.closest('.account-option');
                option.style.background = 'linear-gradient(135deg, #e3f2fd 0%, #bbdefb 100%)';
                option.style.borderColor = '#1976d2';
                option.style.transform = 'translateY(-2px) scale(1.02)';
                option.style.boxShadow = '0 8px 25px rgba(25, 118, 210, 0.3)';
            }
        });

        dropdown.addEventListener('mouseout', (e) => {
            if (e.target.closest('.account-option')) {
                const option = e.target.closest('.account-option');
                option.style.background = 'linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%)';
                option.style.borderColor = '#e9ecef';
                option.style.transform = 'translateY(0) scale(1)';
                option.style.boxShadow = 'none';
            }
        });

        // Handle account selection
        dropdown.addEventListener('click', async (e) => {
            const accountOption = e.target.closest('.account-option');
            if (!accountOption) return;

            const email = accountOption.dataset.email;
            const password = accountOption.dataset.password;
            const role = accountOption.dataset.role;

            // Reset all account options to original state first
            const allAccountOptions = dropdown.querySelectorAll('.account-option');
            allAccountOptions.forEach(option => {
                const originalEmail = option.dataset.email;
                const originalRole = option.dataset.role;
                const originalName = accounts.find(acc => acc.email === originalEmail)?.name;
                
                option.innerHTML = `
                    <div style="font-weight: 700; color: #2c3e50; font-size: 14px; margin-bottom: 6px; display: flex; align-items: center; gap: 8px;">
                        <span style="font-size: 16px;">${originalRole === 'Admin' ? '👑' : '👤'}</span>
                        ${originalName}
                    </div>
                    <div style="color: #6c757d; font-size: 12px; margin-bottom: 4px; display: flex; align-items: center; gap: 6px;">
                        <span>📧</span>
                        ${originalEmail}
                    </div>
                    <div style="color: ${originalRole === 'Admin' ? '#dc3545' : '#28a745'}; font-size: 12px; font-weight: 700; display: flex; align-items: center; gap: 6px;">
                        <span>🔐</span>
                        ${originalRole} Account
                    </div>
                `;
            });

            // Show loading state
            accountOption.innerHTML = `
                <div style="text-align: center; color: #667eea;">
                    <div style="font-size: 14px;">⏳ Logging in...</div>
                    <div style="font-size: 11px; margin-top: 4px;">${role} Account</div>
                </div>
            `;

            try {
                const response = await fetch("/api/auth/login", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ 
                        email, 
                        password, 
                        rememberMe: true 
                    })
                });

                const data = await response.json();
                
                if (response.ok && data?.result?.accessToken) {
                    const token = data.result.accessToken;
                    
                    // Pre-authorize with RAW token (Swagger bearer scheme adds prefix itself)
                    const raw = token.replace(/^Bearer\s+/i, '');
                    ui.preauthorizeApiKey("Bearer", raw);
                    localStorage.setItem("jwt_token", raw);
                    setAuthorizeLoggedInUI();

                    // Show success state
                    accountOption.innerHTML = `
                        <div style="text-align: center; color: #28a745;">
                            <div style="font-size: 14px;">✅ Login Success!</div>
                            <div style="font-size: 11px; margin-top: 4px;">${role} Account</div>
                            <div style="font-size: 10px; margin-top: 2px; color: #6c757d;">Token saved</div>
                        </div>
                    `;

                    // Hide dropdown after success
                    setTimeout(() => {
                        dropdown.style.display = 'none';
                        
                        // Update button to show logged in state
                        quickLoginBtn.style.background = 'linear-gradient(135deg, #28a745 0%, #20c997 100%)';
                        quickLoginBtn.style.boxShadow = '0 4px 12px rgba(40, 167, 69, 0.4)';
                        quickLoginBtn.innerHTML = `
                            <div style="display: flex; align-items: center; gap: 6px;">
                                <span style="font-size: 16px;">✅</span>
                                <span>${role} Active</span>
                            </div>
                        `;
                        
                        // Store current login info
                        quickLoginBtn.dataset.currentRole = role;
                        quickLoginBtn.dataset.currentEmail = email;
                        
                        // Update hover effects for logged in state
                        quickLoginBtn.removeEventListener('mouseenter', quickLoginBtn._originalHoverEnter);
                        quickLoginBtn.removeEventListener('mouseleave', quickLoginBtn._originalHoverLeave);
                        
                        quickLoginBtn._loggedInHoverEnter = () => {
                            quickLoginBtn.style.transform = 'translateY(-2px) scale(1.02)';
                            quickLoginBtn.style.boxShadow = '0 8px 25px rgba(40, 167, 69, 0.6)';
                        };
                        
                        quickLoginBtn._loggedInHoverLeave = () => {
                            quickLoginBtn.style.transform = 'translateY(0) scale(1)';
                            quickLoginBtn.style.boxShadow = '0 4px 12px rgba(40, 167, 69, 0.4)';
                        };
                        
                        quickLoginBtn.addEventListener('mouseenter', quickLoginBtn._loggedInHoverEnter);
                        quickLoginBtn.addEventListener('mouseleave', quickLoginBtn._loggedInHoverLeave);
                        
                    }, 1500);

                } else {
                    throw new Error(data?.result?.message || data?.message || 'Login failed');
                }
            } catch (error) {
                // Show error state
                accountOption.innerHTML = `
                    <div style="text-align: center; color: #dc3545;">
                        <div style="font-size: 14px;">❌ Login Failed</div>
                        <div style="font-size: 11px; margin-top: 4px;">${error.message}</div>
                        <div style="font-size: 10px; margin-top: 2px; color: #6c757d;">Click to retry</div>
                    </div>
                `;
                
                // Reset after 2 seconds
                setTimeout(() => {
                    const originalContent = `
                        <div style="font-weight: 600; color: #2c3e50; font-size: 13px; margin-bottom: 4px;">
                            ${accounts.find(acc => acc.email === email)?.name}
                        </div>
                        <div style="color: #6c757d; font-size: 12px; margin-bottom: 2px;">
                            📧 ${email}
                        </div>
                        <div style="color: #28a745; font-size: 11px; font-weight: 600;">
                            👤 ${role}
                        </div>
                    `;
                    accountOption.innerHTML = originalContent;
                }, 2000);
            }
        });

        // Toggle dropdown on button click
        quickLoginBtn.addEventListener('click', (e) => {
            e.stopPropagation();
            dropdown.style.display = dropdown.style.display === 'block' ? 'none' : 'block';
        });

        // Create container for button and dropdown
        const container = document.createElement('div');
        container.style.cssText = 'position: relative; display: inline-block;';
        container.appendChild(quickLoginBtn);
        container.appendChild(dropdown);

        // Insert after authorize button
        const authorizeBtn = document.querySelector(".authorize, .btn.authorize, button.authorize, .topbar .authorize");
        console.log('Authorize button for insertion:', authorizeBtn);
        
        if (authorizeBtn && authorizeBtn.parentNode) {
            authorizeBtn.parentNode.insertBefore(container, authorizeBtn);
            console.log('Quick Login button inserted successfully');
        } else {
            // Fallback: append to topbar
            if (topbar) {
                topbar.appendChild(container);
                console.log('Quick Login button appended to topbar as fallback');
            } else {
                // Last resort: append to body with fixed positioning
                container.style.position = 'fixed';
                container.style.top = '10px';
                container.style.right = '10px';
                container.style.zIndex = '9999';
                document.body.appendChild(container);
                console.log('Quick Login button appended to body with fixed positioning');
            }
        }

        // Close dropdown when clicking outside
        document.addEventListener('click', (e) => {
            if (!container.contains(e.target)) {
                dropdown.style.display = 'none';
            }
        });
    }

    function customizeSwaggerAuthModal() {
        const modalContent = document.querySelector('.modal-ux-content');
        if (!modalContent || modalContent.dataset.customized === "true") {
            return;
        }

        modalContent.dataset.customized = "true";

        modalContent.innerHTML = `
    <div style="font-family:Segoe UI, Arial, sans-serif; padding: 24px; margin:auto; background: white; border-radius: 12px; color: #333;">
      <div style="text-align: center; margin-bottom: 24px;">
        <h2 style="margin:0 0 8px; font-size:24px; font-weight:700; color: #333;">
          Authorize
        </h2>
        <div style="margin-top: 12px; padding: 12px; background: #e3f2fd; border-radius: 8px; border-left: 4px solid #1976d2;">
          <div style="font-size: 14px; color: #1976d2; font-weight: 600; margin-bottom: 4px;">
            💡 Quick Login Available!
          </div>
          <div style="font-size: 12px; color: #1565c0;">
            Use the "Quick Login" button in the top bar for instant access with pre-configured accounts (Admin/Member)
          </div>
        </div>
      </div>
      
      <div style="display:flex; flex-direction:column; gap:16px;">
        <div>
          <label style="display: block; font-size: 14px; font-weight: 600; color: #666; margin-bottom: 4px;">
            Email Address
          </label>
          <input id="email" placeholder="Enter your email" 
            style="padding:12px 14px; border:2px solid #e9ecef; border-radius:8px; font-size:14px; width: 100%; box-sizing: border-box; transition: border-color 0.2s;" />
        </div>
        
        <div>
          <label style="display: block; font-size: 14px; font-weight: 600; color: #666; margin-bottom: 4px;">
            Password
          </label>
          <input id="password" type="password" placeholder="Enter your password" 
            style="padding:12px 14px; border:2px solid #e9ecef; border-radius:8px; width: 100%; font-size:14px; box-sizing: border-box; transition: border-color 0.2s;" />
        </div>
        
        <div style="display:flex; gap:10px; justify-content:center; margin-top: 8px;">
          <button id="loginCustomAuth" 
            style="padding:10px 50px; background:#28a745; color:#fff; border:0; border-radius:6px; cursor:pointer; font-weight:600; font-size:14px;">
            Authorize
          </button>
        </div>
      </div>

      <div id="loginResult" style="margin-top:16px; font-size:13px; color:#444; display:none; padding: 12px; background: #f8f9fa; border-radius: 6px; border-left: 4px solid #28a745;"></div>
    </div>
  `;

        const inputs = document.querySelectorAll('#email, #password');
        inputs.forEach(input => {
            input.addEventListener('focus', () => {
                input.style.borderColor = '#667eea';
                input.style.boxShadow = '0 0 0 3px rgba(102, 126, 234, 0.1)';
            });
            input.addEventListener('blur', () => {
                input.style.borderColor = '#e9ecef';
                input.style.boxShadow = 'none';
            });
        });

        const doLoginInModal = async () => {
            const email = document.getElementById("email").value;
            const password = document.getElementById("password").value;
            const resultBox = document.getElementById("loginResult");
            resultBox.style.display = "block";
            resultBox.textContent = "Đang đăng nhập...";

            const renderSuccess = (token, message) => {
                const raw = token.replace(/^Bearer\s+/i, '');
                ui.preauthorizeApiKey("Bearer", raw);
                localStorage.setItem("jwt_token", raw);
                if (typeof setAuthorizeLoggedInUI === 'function') {
                    try { setAuthorizeLoggedInUI(); } catch (_) {}
                }
                resultBox.innerHTML = `
          ${message || 'Login thành công!'}<br/>
          <textarea readonly style="width:100%;height:80px;margin-top:8px;border:1px solid #ccc;border-radius:6px;padding:6px;font-family:monospace;">${token}</textarea>
          <button id="copyTokenBtn" style="margin-top:6px;padding:6px 10px;border:0;background:#198754;color:#fff;border-radius:6px;cursor:pointer;">Copy Token</button>
        `;
                const copyBtn = document.getElementById("copyTokenBtn");
                if (copyBtn) {
                    copyBtn.onclick = () => {
                        navigator.clipboard.writeText(token);
                        alert("Token đã copy vào clipboard!");
                    };
                }
                // Close the authorize modal after success
                try {
                    closeAuthorizeModalFully();
                } catch (_) {}
            };

            const renderOtpPrompt = (infoMessage) => {
                resultBox.innerHTML = `
          <div style="margin-bottom:8px;">${infoMessage || 'Yêu cầu xác thực 2 bước. Vui lòng nhập mã OTP.'}</div>
          <div style="display:flex; gap:8px; align-items:center;">
            <input id="otpCode" placeholder="Nhập mã OTP" style="flex:1; padding:10px 12px; border:2px solid #e9ecef; border-radius:8px; font-size:14px;"/>
            <button id="verify2faBtn" style="padding:10px 16px; background:#0d6efd; color:#fff; border:0; border-radius:6px; cursor:pointer; font-weight:600; font-size:14px;">Xác thực</button>
          </div>
          <div style="font-size:12px; color:#6c757d; margin-top:6px;">OTP đã gửi đến số điện thoại của bạn.</div>
        `;

                const verifyBtn = document.getElementById('verify2faBtn');
                verifyBtn.onclick = async () => {
                    const otpCode = (document.getElementById('otpCode').value || '').trim();
                    if (!otpCode) {
                        alert('Vui lòng nhập mã OTP');
                        return;
                    }
                    verifyBtn.disabled = true;
                    const originalText = verifyBtn.textContent;
                    verifyBtn.textContent = 'Đang xác thực...';
                    try {
                        const vRes = await fetch('https://localhost:7263/api/auth/verify-2fa', {
                            method: 'POST',
                            headers: { 'Content-Type': 'application/json' },
                            body: JSON.stringify({ email, otpCode })
                        });
                        const vData = await vRes.json().catch(() => ({}));
                        if (!vRes.ok) {
                            throw new Error(vData?.message || vData?.result?.message || 'Xác thực 2FA thất bại');
                        }
                        const vResult = vData?.result || vData;
                        const token = vResult?.accessToken || vResult?.token || vResult?.access_token;
                        if (!token) {
                            throw new Error('Không nhận được accessToken sau khi xác thực 2FA');
                        }
                        renderSuccess(token, vResult?.message || 'Đăng nhập thành công!');
                    } catch (err) {
                        resultBox.innerHTML = `<div style="color:#dc3545;">${err?.message || err || 'Lỗi xác thực 2FA'}</div>`;
                    } finally {
                        verifyBtn.textContent = originalText;
                        verifyBtn.disabled = false;
                    }
                };
            };

            try {
                const response = await fetch("/api/auth/login", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ email, password, rememberMe: true })
                });

                const data = await response.json().catch(() => ({}));
                if (!response.ok) {
                    throw new Error(data?.message || data?.result?.message || 'Login thất bại!');
                }

                // Chuẩn hoá dữ liệu trả về: có thể được wrap trong result
                const result = data?.result ?? data;

                // Trường hợp cần 2FA
                if (result?.require2FA && !result?.accessToken) {
                    renderOtpPrompt(result?.message || 'Mã xác thực đã được gửi đến số điện thoại của bạn');
                    return;
                }

                // Trường hợp có token
                const token = result?.accessToken || result?.token || result?.access_token;
                if (token) {
                    renderSuccess(token, result?.message || 'Login thành công!');
                    return;
                }

                // Fallback: không có token và không require2FA
                resultBox.textContent = result?.message || 'Login thất bại!';
            } catch (e) {
                resultBox.textContent = e?.message || "Không thể kết nối máy chủ!";
            }
        };

        document.getElementById("loginCustomAuth").onclick = doLoginInModal;
        document.getElementById("closeCustomAuth").onclick = () => {
            const modalRoot = modalContent.closest('.modal-ux');
            if (modalRoot && modalRoot.parentNode) modalRoot.parentNode.removeChild(modalRoot);
        };

        modalContent.addEventListener("keydown", (e) => {
            if (e.key === "Enter") {
                doLoginInModal();
            }
        });
    }

    overrideAuthorizeButton();
    const observerAuthEnhancer = new MutationObserver(() => {
        overrideAuthorizeButton();
        customizeSwaggerAuthModal();
    });
    observerAuthEnhancer.observe(document.body, { childList: true, subtree: true });

    
    function injectGlobalSearchFilter() {
        if (document.getElementById('global-api-filter')) return;

        // Tìm vị trí an toàn để đặt filter (không bị ảnh hưởng bởi link)
        const infoSection = document.querySelector('.info') || document.querySelector('.swagger-ui .info');
        if (!infoSection) return;
        
        // Tìm element cuối cùng trong info section để đặt filter sau đó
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

        // Ngăn chặn click propagation cho toàn bộ filter container
        filterContainer.addEventListener('click', (e) => {
            e.stopPropagation();
        });
        
        filterContainer.addEventListener('mousedown', (e) => {
            e.stopPropagation();
        });

        // Đặt filter sau info section, không bị ảnh hưởng bởi link
        if (lastInfoElement) {
            lastInfoElement.parentNode.insertBefore(filterContainer, lastInfoElement.nextSibling);
        } else {
            infoSection.appendChild(filterContainer);
        }

        setTimeout(applyFilter, 100);
    }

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

        // Đảm bảo contenteditable div hoạt động tốt
        const inputDiv = document.getElementById('example-input');
        
        // Placeholder functionality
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
        
        // Initialize placeholder
        updatePlaceholder();
        
        // Force focus và enable text selection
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

        // Đảm bảo paste hoạt động - multiple event listeners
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

        // Thêm keyboard shortcuts
        inputDiv.addEventListener('keydown', (e) => {
            if (e.ctrlKey && e.key === 'v') {
                e.stopPropagation();
                // Allow default paste behavior
            }
        });

        // Handle input changes
        inputDiv.addEventListener('input', () => {
            if (inputDiv.textContent.trim() !== '') {
                inputDiv.style.color = '#2c3e50';
                inputDiv.style.fontStyle = 'normal';
            }
        });

        // Paste button functionality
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
                // Fallback: focus inputDiv and show message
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

                console.log('Sending request to Gemini API with schema:', schema);
                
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

                console.log('Response status:', response.status);
                console.log('Response headers:', response.headers);
                
                const data = await response.json();
                console.log('Response data:', data);
                
                if (!response.ok) {
                    console.error('API Error:', data);
                    throw new Error(data?.message || `API Error: ${response.status}`);
                }

                const resultArea = document.getElementById('result-area');
                const resultOutput = document.getElementById('result-output');

                // Xử lý response từ ResponseWrapperMiddleware
                let jsonResult = '';
                
                // Kiểm tra cấu trúc response wrapper
                if (data?.result) {
                    // Response được wrap bởi ResponseWrapperMiddleware
                    const result = data.result;
                    if (result?.json) {
                        // Ưu tiên json data
                        jsonResult = JSON.stringify(result.json, null, 2);
                    } else if (result?.raw) {
                        // Nếu raw là string JSON, parse và format lại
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
                    // Nếu có message (lỗi hoặc thông báo)
                    jsonResult = data.message;
                } else if (typeof data === 'object' && data !== null) {
                    // Nếu data là object, format lại
                    jsonResult = JSON.stringify(data, null, 2);
                } else if (typeof data === 'string') {
                    // Nếu data là string, thử parse JSON
                    try {
                        const parsed = JSON.parse(data);
                        jsonResult = JSON.stringify(parsed, null, 2);
                    } catch (e) {
                        jsonResult = data;
                    }
                } else {
                    jsonResult = JSON.stringify(data, null, 2);
                }
                
                console.log('Final result:', jsonResult);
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

    // Simple flow storage helpers
    function getStoredFlows() {
        if (window.__flowsCache && typeof window.__flowsCache === 'object') {
            return window.__flowsCache;
        }
        return { groups: [] };
    }
    function saveStoredFlows(flows) {
        try { localStorage.setItem('swagger_flows', JSON.stringify(flows)); } catch (_) {}
    }

    // Try load flows from server JSON and cache in-memory every time
    async function ensureServerFlowsLoaded() {
        try {
            await fetchFlowsFromServer();
        } catch (_) {}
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
        // Also allow clicking the left title area to toggle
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

            // Card layout for steps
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
        if (!container) return; // requires AI bubble container exists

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
            // Hide bubble while panel is open
            btn.style.display = willOpen ? 'none' : 'flex';
        };
        panel.querySelector('#flows-close').onclick = () => {
            panel.style.display = 'none';
            // Restore bubble when panel closed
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
                // Even if server save fails, reload to re-fetch what is available
                window.location.reload();
            }
        };

        (async () => {
            await ensureServerFlowsLoaded();
            await fetchFlowsFromServer();
            refreshGroupDropdown();
        })();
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
            window.__flowsCache = flows; // refresh cache
        } catch (e) {
            console.warn('Failed to save flows to server.');
        }
    }
};