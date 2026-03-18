/* 
   ========================================
   Library Management System - Dashboard JS
   Interactive UI Functionality
   ======================================== 
*/

document.addEventListener('DOMContentLoaded', function () {
    initSidebar();
    initSearch();
    setActiveNavLink();
});

/* ========== SIDEBAR TOGGLE ========== */
function initSidebar() {
    const sidebarToggleMobile = document.getElementById('sidebarToggleMobile');
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('sidebar');

    if (sidebarToggleMobile) {
        sidebarToggleMobile.addEventListener('click', function () {
            sidebar.classList.toggle('show');
        });
    }

    if (sidebarToggle) {
        sidebarToggle.addEventListener('click', function () {
            sidebar.classList.remove('show');
        });
    }

    // Close sidebar when clicking on a link
    const navLinks = sidebar.querySelectorAll('.nav-link');
    navLinks.forEach(link => {
        link.addEventListener('click', function () {
            if (window.innerWidth <= 768) {
                sidebar.classList.remove('show');
            }
        });
    });
}

/* ========== TABLE SEARCH ========== */
function initSearch() {
    const searchInputs = document.querySelectorAll('.table-search input');

    searchInputs.forEach(input => {
        input.addEventListener('keyup', function () {
            filterTable(this);
        });
    });
}

function filterTable(input) {
    const filter = input.value.toUpperCase();
    const table = input.closest('.table-container')?.querySelector('table');

    if (!table) return;

    const rows = table.querySelectorAll('tbody tr');

    rows.forEach(row => {
        const text = row.textContent.toUpperCase();
        row.style.display = text.includes(filter) ? '' : 'none';
    });
}

/* ========== SET ACTIVE NAV LINK ========== */
function setActiveNavLink() {
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.nav-link');

    navLinks.forEach(link => {
        const href = link.getAttribute('href');
        if (href && currentPath.includes(href.split('/').pop())) {
            link.classList.add('active');
        } else {
            link.classList.remove('active');
        }
    });
}

/* ========== FORM VALIDATION ========== */
function initFormValidation() {
    const forms = document.querySelectorAll('form');

    forms.forEach(form => {
        form.addEventListener('submit', function (event) {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
            }
            form.classList.add('was-validated');
        });
    });
}

document.addEventListener('DOMContentLoaded', initFormValidation);

/* ========== SMOOTH ANIMATIONS ========== */
const observerOptions = {
    threshold: 0.1,
    rootMargin: '0px 0px -50px 0px'
};

const observer = new IntersectionObserver(function (entries) {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.style.animation = 'slideIn 0.5s ease forwards';
            observer.unobserve(entry.target);
        }
    });
}, observerOptions);

document.querySelectorAll('.stat-card, .card').forEach(el => {
    observer.observe(el);
});

/* ========== TOAST NOTIFICATIONS ========== */
function showNotification(message, type = 'info') {
    const alertClass = `alert-${type}`;
    const icon = getIcon(type);

    const alertHTML = `
        <div class="alert ${alertClass} alert-dismissible fade show" role="alert">
            <i class="bi ${icon}"></i> ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;

    const container = document.querySelector('.content-area');
    if (container) {
        container.insertAdjacentHTML('afterbegin', alertHTML);

        // Auto dismiss after 5 seconds
        setTimeout(() => {
            const alert = container.querySelector('.alert');
            if (alert) {
                alert.remove();
            }
        }, 5000);
    }
}

function getIcon(type) {
    const icons = {
        'success': 'bi-check-circle-fill',
        'danger': 'bi-exclamation-triangle-fill',
        'warning': 'bi-exclamation-circle-fill',
        'info': 'bi-info-circle-fill'
    };
    return icons[type] || icons['info'];
}

/* ========== RESPONSIVE HANDLERS ========== */
window.addEventListener('resize', function () {
    const sidebar = document.getElementById('sidebar');
    if (window.innerWidth > 768) {
        sidebar.classList.remove('show');
    }
});

/* ========== DATA TABLE ENHANCEMENTS ========== */
function initDataTables() {
    const tables = document.querySelectorAll('.table');

    tables.forEach(table => {
        // Add hover effect
        const rows = table.querySelectorAll('tbody tr');
        rows.forEach(row => {
            row.addEventListener('mouseenter', function () {
                this.style.backgroundColor = 'rgba(79, 70, 229, 0.05)';
            });
            row.addEventListener('mouseleave', function () {
                this.style.backgroundColor = '';
            });
        });

        // Add zebra striping
        rows.forEach((row, index) => {
            if (index % 2 === 0) {
                row.style.backgroundColor = 'rgba(0, 0, 0, 0.01)';
            }
        });
    });
}

document.addEventListener('DOMContentLoaded', initDataTables);

/* ========== ACTION BUTTONS TOOLTIPS ========== */
function initButtonTooltips() {
    const buttons = document.querySelectorAll('[data-bs-toggle="tooltip"]');
    buttons.forEach(button => {
        new bootstrap.Tooltip(button);
    });
}

document.addEventListener('DOMContentLoaded', initButtonTooltips);

/* ========== CONFIRM DELETE DIALOG ========== */
function confirmDelete(event) {
    if (!confirm('Are you sure you want to delete this item?')) {
        event.preventDefault();
    }
}

// Add to delete buttons
document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', confirmDelete);
});

/* ========== LOADING STATE ========== */
function setLoadingState(button, loading = true) {
    if (loading) {
        button.disabled = true;
        button.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Loading...';
    } else {
        button.disabled = false;
        button.innerHTML = '<i class="bi bi-save"></i> Save';
    }
}

/* ========== RESPONSIVE SIDEBAR ========== */
const style = document.createElement('style');
style.textContent = `
    @media (max-width: 768px) {
        .sidebar {
            position: fixed;
            left: 0;
            top: 0;
            height: 100vh;
            width: 100%;
            z-index: 1050;
            background: rgba(0, 0, 0, 0.5);
        }

        .sidebar .sidebar-header {
            position: relative;
        }
    }
`;
document.head.appendChild(style);
