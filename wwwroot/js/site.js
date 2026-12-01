// TripPortal Interactive UI Scripts (Theme Toggle, Live Search Suggestions, Map Helper, Share, Loading)
(function () {
    const html = document.documentElement;
    const themeToggleBtn = document.getElementById('themeToggleBtn');
    const savedTheme = localStorage.getItem('tp_theme') || 'light';
    applyTheme(savedTheme);

    function applyTheme(theme) {
        html.setAttribute('data-theme', theme);
        localStorage.setItem('tp_theme', theme);
        if (themeToggleBtn) {
            const icon = themeToggleBtn.querySelector('i');
            if (icon) {
                icon.className = theme === 'dark' ? 'bi bi-sun-fill text-warning' : 'bi bi-moon-stars-fill';
            }
        }
    }

    if (themeToggleBtn) {
        themeToggleBtn.addEventListener('click', function () {
            const current = html.getAttribute('data-theme') === 'dark' ? 'dark' : 'light';
            applyTheme(current === 'dark' ? 'light' : 'dark');
        });
    }

    // Live SQL Server Autocomplete Suggestions
    document.querySelectorAll('[data-tp-autocomplete]').forEach(function (input) {
        const boxId = input.getAttribute('data-tp-autocomplete');
        const box = document.getElementById(boxId);
        if (!box) return;

        let debounceTimer;
        input.addEventListener('input', function () {
            clearTimeout(debounceTimer);
            const term = input.value.trim();
            if (term.length < 2) {
                box.style.display = 'none';
                box.innerHTML = '';
                return;
            }
            debounceTimer = setTimeout(async function () {
                try {
                    const res = await fetch(`/Tourist/Suggestions?term=${encodeURIComponent(term)}`);
                    if (!res.ok) return;
                    const items = await res.json();
                    if (!items || items.length === 0) {
                        box.style.display = 'none';
                        return;
                    }
                    box.innerHTML = items.map(item => `
                        <a href="/Destination/${encodeURIComponent(item.slug)}" class="tp-suggestion-item">
                            <div>
                                <div class="fw-semibold">${escapeHtml(item.title)}</div>
                                <small class="text-muted">${escapeHtml(item.subtitle)}</small>
                            </div>
                            <span class="badge rounded-pill bg-info-subtle text-info-emphasis">${escapeHtml(item.type)}</span>
                        </a>
                    `).join('');
                    box.style.display = 'block';
                } catch (e) {
                    box.style.display = 'none';
                }
            }, 220);
        });

        document.addEventListener('click', function (evt) {
            if (!box.contains(evt.target) && evt.target !== input) {
                box.style.display = 'none';
            }
        });
    });

    // Loading animation on navigation forms
    document.querySelectorAll('form[data-tp-loading]').forEach(function (form) {
        form.addEventListener('submit', function () {
            const loader = document.getElementById('tpLoader');
            if (loader) loader.classList.add('active');
        });
    });

    // Share Destination Helper
    window.tpShareDestination = async function (title, url) {
        if (navigator.share) {
            try {
                await navigator.share({ title: title, url: url });
                return;
            } catch { /* fall through */ }
        }
        if (navigator.clipboard) {
            await navigator.clipboard.writeText(url);
            alert('Destination link copied to clipboard!');
        }
    };

    // Leaflet + OpenStreetMap Loader
    window.tpInitMap = async function (elementId, options) {
        const el = document.getElementById(elementId);
        if (!el || typeof L === 'undefined') return;

        const map = L.map(elementId).setView(options.center || [22.5, 79.0], options.zoom || 4);
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 18,
            attribution: '&copy; OpenStreetMap contributors'
        }).addTo(map);

        if (options.singleMarker) {
            const m = options.singleMarker;
            L.marker([m.lat, m.lng]).addTo(map)
                .bindPopup(`<strong>${escapeHtml(m.name)}</strong><br><small>${escapeHtml(m.subtitle || '')}</small>`)
                .openPopup();
            return map;
        }

        if (options.apiUrl) {
            try {
                const res = await fetch(options.apiUrl);
                const markers = await res.json();
                markers.forEach(m => {
                    L.marker([m.lat, m.lng]).addTo(map)
                        .bindPopup(`
                            <div style="min-width:180px">
                                <strong>${escapeHtml(m.name)}</strong><br/>
                                <small class="text-muted">${escapeHtml(m.state ? m.state + ', ' : '')}${escapeHtml(m.country)}</small><br/>
                                <span class="badge bg-primary mt-1">${escapeHtml(m.category)}</span><br/>
                                <a href="/Destination/${encodeURIComponent(m.slug)}" class="d-inline-block mt-2 fw-semibold">View Details &rarr;</a>
                            </div>
                        `);
                });
            } catch (err) {
                console.error('Map marker loading failed:', err);
            }
        }
        return map;
    };

    function escapeHtml(str) {
        return String(str || '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }
})();
