(function () {
  'use strict';

  // Remove no-js flag
  document.body.classList.remove('no-js');

  // Dynamic copyright year
  var yrEl = document.getElementById('yr');
  if (yrEl) {
    yrEl.textContent = new Date().getFullYear();
  }

  // Sticky nav header state
  var nav = document.getElementById('nav-header') || document.getElementById('nav');
  if (nav) {
    var checkScroll = function () {
      nav.classList.toggle('scrolled', window.scrollY > 8);
    };
    checkScroll();
    window.addEventListener('scroll', checkScroll, { passive: true });
  }

  // Mobile menu burger toggle
  var burger = document.getElementById('burger-btn') || document.getElementById('burger');
  var menu = document.getElementById('nav-menu') || document.getElementById('links');
  if (burger && menu) {
    burger.onclick = function (e) {
      e.stopPropagation();
      var isOpen = menu.classList.toggle('open');
      burger.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
    };

    menu.addEventListener('click', function (e) {
      if (e.target.tagName === 'A') {
        menu.classList.remove('open');
        burger.setAttribute('aria-expanded', 'false');
      }
    });

    document.addEventListener('click', function (e) {
      if (!menu.contains(e.target) && !burger.contains(e.target) && menu.classList.contains('open')) {
        menu.classList.remove('open');
        burger.setAttribute('aria-expanded', 'false');
      }
    });
  }

  // Tabs switching strictly scoped to legacy .tablist explorer (never Bootstrap pills)
  var tabs = Array.prototype.slice.call(document.querySelectorAll('.tablist [role=tab]'));
  function pick(id, setFocus) {
    tabs.forEach(function (t) {
      var on = (t.id === 'tab-' + id || t.id === id);
      t.setAttribute('aria-selected', on ? 'true' : 'false');
      t.tabIndex = on ? 0 : -1;
      if (on && setFocus) t.focus();
      var panelId = t.getAttribute('aria-controls');
      var p = document.getElementById(panelId);
      if (p) p.hidden = !on;
    });
  }

  tabs.forEach(function (t, i) {
    t.addEventListener('click', function () {
      pick(t.id.replace(/^tab-/, ''), false);
    });
    t.addEventListener('keydown', function (e) {
      var n = (e.key === 'ArrowDown' || e.key === 'ArrowRight') ? 1 : (e.key === 'ArrowUp' || e.key === 'ArrowLeft') ? -1 : 0;
      if (n) {
        e.preventDefault();
        var nextTab = tabs[(i + n + tabs.length) % tabs.length];
        pick(nextTab.id.replace(/^tab-/, ''), true);
      }
    });
  });

  document.querySelectorAll('[data-tab]').forEach(function (a) {
    a.addEventListener('click', function () {
      pick(a.getAttribute('data-tab'), false);
    });
  });

  // Preselect product in contact form
  document.querySelectorAll('[data-product]').forEach(function (a) {
    a.addEventListener('click', function () {
      var prod = a.getAttribute('data-product');
      var sel = document.querySelector('select[name$="ddlPreferredService"]') || document.getElementById('solution');
      if (sel) {
        for (var i = 0; i < sel.options.length; i++) {
          if (sel.options[i].text.toLowerCase() === prod.toLowerCase() ||
              sel.options[i].value.toLowerCase() === prod.toLowerCase()) {
            sel.selectedIndex = i;
            break;
          }
        }
      }
    });
  });

  // Navigation active highlighting on scroll (IntersectionObserver)
  var secIds = ['platforms', 'features', 'solutions', 'compare', 'pricing', 'support', 'about', 'contact'];
  var secs = secIds.map(function (id) { return document.getElementById(id); }).filter(Boolean);

  if ('IntersectionObserver' in window && secs.length > 0) {
    var navLinks = document.querySelectorAll('.nav-menu a, .links a');
    var navIo = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) {
          var targetId = entry.target.id;
          navLinks.forEach(function (link) {
            var href = link.getAttribute('href') || '';
            var isMatch = (href === '#' + targetId || href.endsWith('#' + targetId));
            link.classList.toggle('on', isMatch);
          });
        }
      });
    }, { rootMargin: '-40% 0px -50% 0px' });

    secs.forEach(function (s) { navIo.observe(s); });
  }

  // Scroll reveal
  if ('IntersectionObserver' in window) {
    var ro = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) {
          entry.target.classList.add('in');
          ro.unobserve(entry.target);
        }
      });
    }, { threshold: 0.12 });

    document.querySelectorAll('.reveal').forEach(function (el) {
      ro.observe(el);
    });
  } else {
    document.querySelectorAll('.reveal').forEach(function (el) {
      el.classList.add('in');
    });
  }

  // Legal modal dialogs
  var dialog = document.getElementById('legal-dialog') || document.getElementById('legal');
  var dialogTitle = document.getElementById('legal-dialog-title') || document.getElementById('lt');
  var dialogBody = document.getElementById('legal-dialog-body');

  var legalTexts = {
    'Terms of Service': 'These Terms of Service govern the access and use of corporate email hosting and related consultation services provided by SuperEmailServers.com. Service terms, mailbox storage thresholds, renewal dates, and acceptable utilization standards are agreed upon registration and plan activation.',
    'Privacy Policy': 'At SuperEmailServers.com, we respect customer privacy and confidential business correspondence. We process client account records strictly in accordance with applicable data protection legislation. Domain records, administrative logs, and billing details are never sold or shared with unauthorized third parties.',
    'Refund / Cancellation Policy': 'Subscriptions may be cancelled prior to scheduled renewal terms in accordance with the specific license agreement. Because email accounts and productivity licenses are provisioned with underlying partners immediately, refunds for partial service terms are subject to provider confirmation and standard service agreements.',
    'Acceptable Use Policy': 'SuperEmailServers.com services are dedicated to bona fide corporate and business email communication between individuals, teams, and clients. Automated bulk promotional marketing, spamming, unsolicited outreach, phishing, and high-volume SMTP relay campaigns are strictly prohibited on this platform. For high-volume marketing campaigns, customers should utilize dedicated delivery infrastructure at SuperMailServers.com.'
  };

  document.querySelectorAll('[data-legal]').forEach(function (link) {
    link.addEventListener('click', function (e) {
      e.preventDefault();
      var key = link.getAttribute('data-legal');
      if (dialogTitle) dialogTitle.textContent = key;
      if (dialogBody) dialogBody.textContent = legalTexts[key] || 'Policy documentation available upon request.';
      if (dialog && typeof dialog.showModal === 'function') {
        dialog.showModal();
      } else {
        alert(key + ':\n\n' + (legalTexts[key] || 'Policy placeholder.'));
      }
    });
  });

  var closeBtn = document.getElementById('legal-dialog-close');
  if (closeBtn && dialog) {
    closeBtn.addEventListener('click', function () {
      dialog.close();
    });
  }
})();
