function setAuthorizeLoggedInUI(ui) {
    const authorizeBtn = document.querySelector(".topbar .authorize, button.authorize");
    if (!authorizeBtn) return;
    ui = ui || window.__swaggerUI;
    
    try {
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
                resetAuthorizeUI();
            }, true);
            if (authorizeBtn.parentNode) {
                authorizeBtn.parentNode.insertBefore(logoutBtn, authorizeBtn);
            }
        }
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
    
    addQuickLoginButton();
}

function addQuickLoginButton() {
    if (document.getElementById('quick-login-btn')) {
        return;
    }

    let topbar = document.querySelector('.topbar') || 
                document.querySelector('.swagger-ui .topbar') || 
                document.querySelector('.topbar-wrapper .topbar') ||
                document.querySelector('.swagger-ui .topbar-wrapper') ||
                document.querySelector('[class*="topbar"]');
    
    if (!topbar) {
        const authorizeBtn = document.querySelector('.authorize, .btn.authorize, button.authorize');
        if (authorizeBtn && authorizeBtn.parentNode) {
            topbar = authorizeBtn.parentNode;
        } else {
            return;
        }
    }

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

    if (!document.getElementById('slide-down-animation')) {
        const style = document.createElement('style');
        style.id = 'slide-down-animation';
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
    }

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

    dropdown.addEventListener('click', async (e) => {
        const accountOption = e.target.closest('.account-option');
        if (!accountOption) return;

        const email = accountOption.dataset.email;
        const password = accountOption.dataset.password;
        const role = accountOption.dataset.role;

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
                    rememberMe: false
                })
            });

            const data = await response.json();
            const result = data?.result ?? data;
            const token = result?.accessToken;
            
            if (response.ok && token) {
                const raw = token.replace(/^Bearer\s+/i, '');
                const ui = window.__swaggerUI;
                if (ui) {
                    ui.preauthorizeApiKey("Bearer", raw);
                }
                localStorage.setItem("jwt_token", raw);
                setAuthorizeLoggedInUI(ui);

                accountOption.innerHTML = `
                    <div style="text-align: center; color: #28a745;">
                        <div style="font-size: 14px;">✅ Login Success!</div>
                        <div style="font-size: 11px; margin-top: 4px;">${role} Account</div>
                        <div style="font-size: 10px; margin-top: 2px; color: #6c757d;">Token saved</div>
                    </div>
                `;

                setTimeout(() => {
                    dropdown.style.display = 'none';
                    
                    quickLoginBtn.style.background = 'linear-gradient(135deg, #28a745 0%, #20c997 100%)';
                    quickLoginBtn.style.boxShadow = '0 4px 12px rgba(40, 167, 69, 0.4)';
                    quickLoginBtn.innerHTML = `
                        <div style="display: flex; align-items: center; gap: 6px;">
                            <span style="font-size: 16px;">✅</span>
                            <span>${role} Active</span>
                        </div>
                    `;
                    
                    quickLoginBtn.dataset.currentRole = role;
                    quickLoginBtn.dataset.currentEmail = email;
                    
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
                const errorResult = data?.result ?? data;
                const errorMessage = errorResult?.message || data?.message || errorResult?.error?.message || 'Login failed';
                throw new Error(errorMessage);
            }
        } catch (error) {
            accountOption.innerHTML = `
                <div style="text-align: center; color: #dc3545;">
                    <div style="font-size: 14px;">❌ Login Failed</div>
                    <div style="font-size: 11px; margin-top: 4px;">${error.message}</div>
                    <div style="font-size: 10px; margin-top: 2px; color: #6c757d;">Click to retry</div>
                </div>
            `;
            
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

    quickLoginBtn.addEventListener('click', (e) => {
        e.stopPropagation();
        dropdown.style.display = dropdown.style.display === 'block' ? 'none' : 'block';
    });

    const container = document.createElement('div');
    container.style.cssText = 'position: relative; display: inline-block;';
    container.appendChild(quickLoginBtn);
    container.appendChild(dropdown);

    const authorizeBtn = document.querySelector(".authorize, .btn.authorize, button.authorize, .topbar .authorize");
    
    if (authorizeBtn && authorizeBtn.parentNode) {
        authorizeBtn.parentNode.insertBefore(container, authorizeBtn);
    } else {
        if (topbar) {
            topbar.appendChild(container);
        } else {
            container.style.position = 'fixed';
            container.style.top = '10px';
            container.style.right = '10px';
            container.style.zIndex = '9999';
            document.body.appendChild(container);
        }
    }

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
    const ui = window.__swaggerUI;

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
            if (ui) {
                ui.preauthorizeApiKey("Bearer", raw);
            }
            localStorage.setItem("jwt_token", raw);
            setAuthorizeLoggedInUI(ui);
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
                const errorResult = data?.result ?? data;
                const errorMessage = errorResult?.message || data?.message || errorResult?.error?.message || 'Login thất bại!';
                throw new Error(errorMessage);
            }

            const result = data?.result ?? data;
            const require2FA = result?.require2FA || result?.requireTwoFactor || false;
            const token = result?.accessToken || result?.token || result?.access_token;
            
            if (require2FA && !token) {
                renderOtpPrompt(result?.message || 'Mã xác thực đã được gửi đến số điện thoại của bạn');
                return;
            }

            if (token) {
                renderSuccess(token, result?.message || 'Login thành công!');
                return;
            }

            resultBox.textContent = result?.message || 'Login thất bại!';
        } catch (e) {
            resultBox.textContent = e?.message || "Không thể kết nối máy chủ!";
        }
    };

    document.getElementById("loginCustomAuth").onclick = doLoginInModal;
    document.getElementById("closeCustomAuth")?.addEventListener('click', () => {
        const modalRoot = modalContent.closest('.modal-ux');
        if (modalRoot && modalRoot.parentNode) modalRoot.parentNode.removeChild(modalRoot);
    });

    modalContent.addEventListener("keydown", (e) => {
        if (e.key === "Enter") {
            doLoginInModal();
        }
    });
}

