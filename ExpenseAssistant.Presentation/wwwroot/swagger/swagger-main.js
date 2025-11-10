window.__swaggerUI = null;
window.__swaggerTimingByUrl = window.__swaggerTimingByUrl || {};

window.onload = function () {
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
                setTimeout(() => {
                    if (typeof addQuickLoginButton === 'function') {
                        addQuickLoginButton();
                    }
                }, 1000);
                
                setTimeout(() => {
                    if (!document.getElementById('quick-login-btn') && typeof addQuickLoginButton === 'function') {
                        addQuickLoginButton();
                    }
                }, 3000);
                
                if (typeof injectGlobalSearchFilter === 'function') {
                    injectGlobalSearchFilter();
                }
                if (typeof injectAiBubble === 'function') {
                    injectAiBubble();
                }
                if (typeof injectFlowsBubble === 'function') {
                    injectFlowsBubble();
                }
                if (typeof injectFlowsViewer === 'function') {
                    injectFlowsViewer();
                }
                
                const existingToken = localStorage.getItem('jwt_token');
                if (existingToken) {
                    try {
                        const raw = existingToken.replace(/^Bearer\s+/i, '');
                        ui.preauthorizeApiKey("Bearer", raw);
                        localStorage.setItem('jwt_token', raw);
                        if (typeof setAuthorizeLoggedInUI === 'function') {
                            setAuthorizeLoggedInUI(ui);
                        }
                    } catch (_) {}
                }
            } catch (_) { }
        }
    });

    window.__swaggerUI = ui;

    ui.initOAuth({
        clientId: "swagger-ui",
        clientSecret: "secret",
    });

    if (typeof overrideAuthorizeButton === 'function') {
        overrideAuthorizeButton();
    }
    
    const observerAuthEnhancer = new MutationObserver(() => {
        if (typeof overrideAuthorizeButton === 'function') {
            overrideAuthorizeButton();
        }
        if (typeof customizeSwaggerAuthModal === 'function') {
            customizeSwaggerAuthModal();
        }
    });
    observerAuthEnhancer.observe(document.body, { childList: true, subtree: true });
};

