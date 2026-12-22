(function () {
  'use strict';

  document.addEventListener('DOMContentLoaded', function () {
    // Sticky navbar shadow
    var navbar = document.querySelector('.ses-navbar');
    if (navbar) {
      var toggleNavShadow = function () {
        navbar.classList.toggle('scrolled', window.scrollY > 12);
      };
      toggleNavShadow();
      window.addEventListener('scroll', toggleNavShadow, { passive: true });
    }

    // Top bar INR / USD currency switcher + Monthly / Yearly billing cycle switcher
    var currencyBtns = Array.prototype.slice.call(document.querySelectorAll('.ses-currency-btn'));
    var billingBtns = Array.prototype.slice.call(document.querySelectorAll('.ses-billing-btn'));
    var refreshEnquiryPackageCurrency = null;
    var refreshMigrationTierCurrency = null;

    function getCurrency() {
      try { return localStorage.getItem('ses_currency') === 'USD' ? 'USD' : 'INR'; } catch (e) { return 'INR'; }
    }

    function getBillingCycle() {
      try { return localStorage.getItem('ses_billing_cycle') === 'monthly' ? 'monthly' : 'yearly'; } catch (e) { return 'yearly'; }
    }

    function escapeHtml(str) {
      return String(str).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }

    function formatLeadingCurrencyHtml(raw) {
      var s = String(raw || '').trim();
      var m = s.match(/^([₹$])\s*([0-9][0-9,\.]*)(.*)$/);
      if (!m) return escapeHtml(s);
      return '<span class="ses-cur-sym">' + escapeHtml(m[1]) + '</span><span class="ses-cur-num">' + escapeHtml(m[2]) + '</span>' + escapeHtml(m[3]);
    }

    function updatePricingCards(currency, cycle) {
      var isUsd = currency === 'USD';
      var isYearly = cycle === 'yearly';

      document.querySelectorAll('[data-yearly-perks]').forEach(function (perksEl) {
        perksEl.classList.toggle('d-none', !isYearly);
      });

      document.querySelectorAll('.ses-price-box').forEach(function (box) {
        if (box.getAttribute('data-custom-quote') === 'true') {
          var fallbackVal = isUsd ? box.getAttribute('data-usd') : box.getAttribute('data-inr');
          var valEl = box.querySelector('.ses-price-value');
          if (valEl && fallbackVal) valEl.textContent = fallbackVal;
          return;
        }

        // Legacy static data-inr/data-usd summary elements (e.g., Enquiry page summary)
        if (!box.hasAttribute('data-inr-monthly')) {
          var nextText = isUsd ? box.getAttribute('data-usd') : box.getAttribute('data-inr');
          var valTarget = box.querySelector('.ses-price-value') || box;
          if (nextText && valTarget) valTarget.textContent = nextText;
          return;
        }

        var unitLabel = box.getAttribute('data-unit-label') || 'mailbox';
        var annualMonths = parseInt(box.getAttribute('data-annual-months') || '10', 10);
        var isFixedAnnual = annualMonths === 12;
        var mInr = parseFloat(box.getAttribute('data-inr-monthly') || '0');
        var mUsd = parseFloat(box.getAttribute('data-usd-monthly') || '0');
        var amountEl = box.querySelector('.ses-price-amount');
        var unitEl = box.querySelector('.ses-price-unit');
        var billedEl = box.querySelector('.ses-price-billed');
        var saveEl = box.querySelector('.ses-save-pill');
        var periodEl = box.querySelector('.ses-price-period');

        if (isUsd) {
          var annUsd = mUsd * annualMonths;
          var fullUsd = mUsd * 12;
          var saveUsd = fullUsd - annUsd;
          var effUsd = isFixedAnnual ? mUsd : (annUsd / 12);

          if (isYearly) {
            if (amountEl) amountEl.innerHTML = '<span class="ses-cur-sym">$</span><span class="ses-cur-num">' + effUsd.toFixed(2) + '</span>';
            if (unitEl) unitEl.textContent = '/ ' + unitLabel + ' / month';
            if (billedEl) {
              billedEl.classList.remove('d-none');
              billedEl.innerHTML = isFixedAnnual
                ? 'Billed $' + annUsd.toFixed(2) + ' / year'
                : 'Billed $' + annUsd.toFixed(2) + ' / year <span class="ses-price-strike">($' + fullUsd.toFixed(2) + ')</span>';
            }
            if (saveEl) {
              saveEl.classList.toggle('d-none', isFixedAnnual);
              if (!isFixedAnnual) saveEl.innerHTML = '<i class="bi bi-tag-fill"></i><span>Save $' + saveUsd.toFixed(2) + ' — 2 months free (17% off)</span>';
            }
            if (periodEl) periodEl.textContent = 'Excl. taxes · Paid annually';
          } else {
            if (amountEl) amountEl.innerHTML = '<span class="ses-cur-sym">$</span><span class="ses-cur-num">' + mUsd.toFixed(2) + '</span>';
            if (unitEl) unitEl.textContent = '/ ' + unitLabel + ' / month';
            if (billedEl) billedEl.classList.add('d-none');
            if (saveEl) {
              saveEl.classList.toggle('d-none', isFixedAnnual);
              if (!isFixedAnnual) saveEl.innerHTML = '<i class="bi bi-info-circle"></i><span>Switch to Yearly to save 17% (2 months free)</span>';
            }
            if (periodEl) periodEl.textContent = 'Excl. taxes · Billed monthly';
          }
        } else {
          var annInr = mInr * annualMonths;
          var fullInr = mInr * 12;
          var saveInr = fullInr - annInr;
          var effInr = isFixedAnnual ? mInr : Math.round(annInr / 12);
          var dispEffInr = effInr.toLocaleString('en-IN', { minimumFractionDigits: Number.isInteger(effInr) ? 0 : 2, maximumFractionDigits: 2 });

          if (isYearly) {
            if (amountEl) amountEl.innerHTML = '<span class="ses-cur-sym">₹</span><span class="ses-cur-num">' + dispEffInr + '</span>';
            if (unitEl) unitEl.textContent = '/ ' + unitLabel + ' / month';
            if (billedEl) {
              billedEl.classList.remove('d-none');
              billedEl.innerHTML = isFixedAnnual
                ? 'Billed ₹' + Math.round(annInr).toLocaleString('en-IN') + ' / year'
                : 'Billed ₹' + Math.round(annInr).toLocaleString('en-IN') + ' / year <span class="ses-price-strike">(₹' + Math.round(fullInr).toLocaleString('en-IN') + ')</span>';
            }
            if (saveEl) {
              saveEl.classList.toggle('d-none', isFixedAnnual);
              if (!isFixedAnnual) saveEl.innerHTML = '<i class="bi bi-tag-fill"></i><span>Save ₹' + Math.round(saveInr).toLocaleString('en-IN') + ' — 2 months free (17% off)</span>';
            }
            if (periodEl) periodEl.textContent = 'Excl. 18% GST · Paid annually';
          } else {
            var dispInr = mInr.toLocaleString('en-IN', { minimumFractionDigits: Number.isInteger(mInr) ? 0 : 2, maximumFractionDigits: 2 });
            if (amountEl) amountEl.innerHTML = '<span class="ses-cur-sym">₹</span><span class="ses-cur-num">' + dispInr + '</span>';
            if (unitEl) unitEl.textContent = '/ ' + unitLabel + ' / month';
            if (billedEl) billedEl.classList.add('d-none');
            if (saveEl) {
              saveEl.classList.toggle('d-none', isFixedAnnual);
              if (!isFixedAnnual) saveEl.innerHTML = '<i class="bi bi-info-circle"></i><span>Switch to Yearly to save 17% (2 months free)</span>';
            }
            if (periodEl) periodEl.textContent = 'Excl. 18% GST · Billed monthly';
          }
        }
      });

      // Also update any generic currency-switched labels outside .ses-price-box
      document.querySelectorAll('[data-inr][data-usd]').forEach(function (el) {
        if (el.classList.contains('ses-price-box')) return;
        var nextText = isUsd ? el.getAttribute('data-usd') : el.getAttribute('data-inr');
        var valTarget = el.querySelector('.ses-price-value') || el;
        if (nextText && valTarget) {
          valTarget.innerHTML = formatLeadingCurrencyHtml(nextText);
        }
      });

      equalizePricingCards();
    }

    function equalizePricingCards() {
      var rows = document.querySelectorAll('.ses-pricing-row');
      if (!rows.length) return;

      var sectionSelectors = [
        '.ses-plan-header',
        '.ses-price-box',
        '.ses-spec-grid',
        '.ses-plan-badge-wrap',
        '.ses-plan-meta'
      ];

      rows.forEach(function (row) {
        var cards = Array.prototype.slice.call(row.querySelectorAll('.ses-pricing-card'));
        if (!cards.length) return;

        // Clear previous height locks first so natural heights can be measured cleanly
        cards.forEach(function (card) {
          sectionSelectors.forEach(function (sel) {
            var el = card.querySelector(sel);
            if (el) el.style.minHeight = '';
          });
        });

        // On mobile stacked single-column view, leave natural compact heights
        if (window.innerWidth < 768) return;

        // Group cards by visual horizontal row using column top position
        var visualRows = [];
        cards.forEach(function (card) {
          var col = card.parentElement || card;
          var top = Math.round(col.getBoundingClientRect().top);
          var group = visualRows.find(function (g) { return Math.abs(g.top - top) < 16; });
          if (!group) {
            group = { top: top, cards: [] };
            visualRows.push(group);
          }
          group.cards.push(card);
        });

        visualRows.forEach(function (group) {
          if (group.cards.length < 2) return;
          sectionSelectors.forEach(function (sel) {
            var maxH = 0;
            group.cards.forEach(function (card) {
              var el = card.querySelector(sel);
              if (el) {
                var h = el.getBoundingClientRect().height;
                if (h > maxH) maxH = h;
              }
            });
            if (maxH > 0) {
              var lockPx = Math.ceil(maxH) + 'px';
              group.cards.forEach(function (card) {
                var el = card.querySelector(sel);
                if (el) el.style.minHeight = lockPx;
              });
            }
          });
        });
      });
    }

    var resizeTimer = null;
    window.addEventListener('resize', function () {
      clearTimeout(resizeTimer);
      resizeTimer = setTimeout(equalizePricingCards, 120);
    });
    if (document.fonts && document.fonts.ready) {
      document.fonts.ready.then(equalizePricingCards);
    }

    function applyCurrency(currency) {
      var chosen = currency === 'USD' ? 'USD' : 'INR';
      try { localStorage.setItem('ses_currency', chosen); } catch (e) {}

      currencyBtns.forEach(function (btn) {
        var isTarget = btn.getAttribute('data-currency') === chosen;
        btn.classList.toggle('active', isTarget);
        btn.classList.toggle('btn-primary', isTarget);
        btn.classList.toggle('btn-outline-primary', !isTarget);
        btn.classList.toggle('text-white', !isTarget);
        btn.setAttribute('aria-pressed', isTarget ? 'true' : 'false');
      });

      updatePricingCards(chosen, getBillingCycle());
      if (typeof updateHybridEstimate === 'function') {
        updateHybridEstimate();
      }
      if (typeof refreshEnquiryPackageCurrency === 'function') {
        refreshEnquiryPackageCurrency();
      }
      if (typeof refreshMigrationTierCurrency === 'function') {
        refreshMigrationTierCurrency();
      }
    }

    function applyBillingCycle(cycle) {
      var chosen = cycle === 'monthly' ? 'monthly' : 'yearly';
      try { localStorage.setItem('ses_billing_cycle', chosen); } catch (e) {}

      billingBtns.forEach(function (btn) {
        var isTarget = btn.getAttribute('data-billing-cycle') === chosen;
        btn.classList.toggle('active', isTarget);
        btn.setAttribute('aria-pressed', isTarget ? 'true' : 'false');
        if (btn.closest('#ses-calculator-card')) {
          btn.classList.toggle('btn-info', isTarget);
          btn.classList.toggle('text-white', isTarget);
          btn.classList.toggle('btn-outline-light', !isTarget);
        }
      });

      updatePricingCards(getCurrency(), chosen);
      if (typeof updateCalculatorEstimate === 'function') {
        updateCalculatorEstimate();
      }
    }

    if (currencyBtns.length > 0 || billingBtns.length > 0) {
      applyCurrency(getCurrency());
      applyBillingCycle(getBillingCycle());

      currencyBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
          applyCurrency(btn.getAttribute('data-currency'));
          if (typeof updateCalculatorEstimate === 'function') {
            updateCalculatorEstimate();
          }
        });
      });

      billingBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
          applyBillingCycle(btn.getAttribute('data-billing-cycle'));
        });
      });
    }

    // Reference FAQ Tabs (category pills + search + accordion filtering)
    document.querySelectorAll('[data-ses-faq-root]').forEach(function (faqRoot) {
      var searchInput = faqRoot.querySelector('.ses-faq-search');
      var catPills = Array.prototype.slice.call(faqRoot.querySelectorAll('.ses-faq-cat-pill'));
      var faqItems = Array.prototype.slice.call(faqRoot.querySelectorAll('.faq-item-entry'));
      var emptyMsg = faqRoot.querySelector('.ses-faq-empty');

      function filterFaqs() {
        var query = searchInput ? searchInput.value.toLowerCase().trim() : '';
        var activeBtn = faqRoot.querySelector('.ses-faq-cat-pill.active');
        var activeCat = activeBtn ? activeBtn.getAttribute('data-category') : 'All FAQs';
        var visibleCount = 0;

        faqItems.forEach(function (item) {
          var itemCat = item.getAttribute('data-category') || '';
          var qText = (item.querySelector('.accordion-button')?.textContent || '').toLowerCase();
          var aText = (item.querySelector('.accordion-body')?.textContent || '').toLowerCase();

          var matchCat = activeCat === 'All FAQs' || activeCat === 'All' || itemCat === activeCat;
          var matchQuery = !query || qText.indexOf(query) !== -1 || aText.indexOf(query) !== -1;

          if (matchCat && matchQuery) {
            item.style.display = '';
            visibleCount++;
          } else {
            item.style.display = 'none';
          }
        });

        if (emptyMsg) {
          emptyMsg.classList.toggle('d-none', visibleCount > 0);
        }
      }

      catPills.forEach(function (pill, index) {
        pill.addEventListener('click', function () {
          catPills.forEach(function (p) {
            p.classList.remove('active');
            p.setAttribute('aria-selected', 'false');
          });
          pill.classList.add('active');
          pill.setAttribute('aria-selected', 'true');
          filterFaqs();
        });

        pill.addEventListener('keydown', function (e) {
          var delta = e.key === 'ArrowRight' ? 1 : e.key === 'ArrowLeft' ? -1 : 0;
          if (delta !== 0) {
            e.preventDefault();
            var next = catPills[(index + delta + catPills.length) % catPills.length];
            next.focus();
            next.click();
          }
        });
      });

      if (searchInput) {
        searchInput.addEventListener('input', filterFaqs);
      }
    });

    // Interactive Email Price Calculator (all 7 platforms & all 21 plans from catalog JSON)
    var calcCard = document.getElementById('ses-calculator-card');
    var calcCatalogEl = document.getElementById('ses-calc-catalog-json');
    var calcPlatformSelect = document.getElementById('calc-platform-select');
    var calcPlanSelect = document.getElementById('calc-plan-select');
    var calcMailboxes = document.getElementById('calc-mailboxes-slider');
    var calcMailboxesVal = document.getElementById('calc-mailboxes-val');
    var calcCurrencySymbol = document.getElementById('calc-currency-symbol');
    var calcTotalPrice = document.getElementById('calc-total-price');
    var calcPeriodLabel = document.getElementById('calc-period-label');
    var calcYearlyTotal = document.getElementById('calc-yearly-total');
    var calcRecPlan = document.getElementById('calc-rec-plan');
    var calcPerUser = document.getElementById('calc-per-user');
    var calcApplyBtn = document.getElementById('calc-apply-btn');

    var calcCatalog = [];
    if (calcCatalogEl) {
      try { calcCatalog = JSON.parse(calcCatalogEl.textContent || '[]'); } catch (e) { calcCatalog = []; }
    }

    function repopulateCalcPlans() {
      if (!calcPlatformSelect || !calcPlanSelect || calcCatalog.length === 0) return;
      var plat = calcCatalog.find(function (s) { return s.slug === calcPlatformSelect.value; }) || calcCatalog[0];
      if (!plat) return;

      calcPlanSelect.innerHTML = '';
      plat.packages.forEach(function (pkg, idx) {
        var opt = document.createElement('option');
        opt.value = pkg.slug;
        opt.textContent = pkg.name + ' (' + pkg.storage + ')';
        if (idx === 1 && plat.packages.length > 1) opt.selected = true;
        calcPlanSelect.appendChild(opt);
      });
      updateCalculatorEstimate();
    }

    function updateCalculatorEstimate() {
      if (!calcCard || !calcPlatformSelect || !calcPlanSelect || !calcMailboxes || calcCatalog.length === 0) return;

      var plat = calcCatalog.find(function (s) { return s.slug === calcPlatformSelect.value; }) || calcCatalog[0];
      var pkg = plat ? (plat.packages.find(function (p) { return p.slug === calcPlanSelect.value; }) || plat.packages[0]) : null;
      if (!plat || !pkg) return;

      var qtyDefault = (plat.unitLabel === 'server') ? 1 : 10;
      var mailboxes = parseInt(calcMailboxes.value, 10) || qtyDefault;
      var activeCurrency = getCurrency();
      var isYearly = getBillingCycle() === 'yearly';
      var isServerUnit = plat.unitLabel === 'server';
      var unitSing = isServerUnit ? 'Server' : 'Mailbox';
      var unitPlur = isServerUnit ? 'Servers' : 'Mailboxes';
      var unitSingLower = unitSing.toLowerCase();
      var unitPlurLower = unitPlur.toLowerCase();

      if (calcMailboxesVal) {
        calcMailboxesVal.textContent = mailboxes + ' ' + (mailboxes === 1 ? unitSing : unitPlur);
      }
      if (calcRecPlan) {
        calcRecPlan.textContent = plat.name + ' — ' + pkg.name;
      }

      var isUsd = activeCurrency === 'USD';
      if (pkg.isCustomQuote) {
        if (calcCurrencySymbol) calcCurrencySymbol.textContent = '';
        if (calcTotalPrice) calcTotalPrice.textContent = 'Custom Quote';
        if (calcPeriodLabel) calcPeriodLabel.textContent = '';
        if (calcYearlyTotal) calcYearlyTotal.classList.add('d-none');
        if (calcPerUser) {
          calcPerUser.textContent = pkg.storage + ' · ' + mailboxes + ' ' + (mailboxes === 1 ? unitSingLower : unitPlurLower) + ' · Tailored volume licensing';
        }
      } else {
        var annualMonths = plat.annualMonths || 10;
        var isFixedAnnual = annualMonths === 12;
        var unitRate = isUsd ? (pkg.rateUsd || 0) : (pkg.rateInr || 0);
        var monthlySubtotal = unitRate * mailboxes;
        var annualTotal = monthlySubtotal * annualMonths;
        var fullAnnualTotal = monthlySubtotal * 12;
        var annualSave = fullAnnualTotal - annualTotal;
        var effMonthlyTotal = isFixedAnnual ? monthlySubtotal : (annualTotal / 12);

        if (calcCurrencySymbol) calcCurrencySymbol.textContent = isUsd ? '$' : '₹';
        if (calcPeriodLabel) calcPeriodLabel.textContent = isYearly ? '/ month (annual)' : '/ month';

        if (calcTotalPrice) {
          var dispTotal = isYearly ? effMonthlyTotal : monthlySubtotal;
          calcTotalPrice.textContent = isUsd
            ? dispTotal.toLocaleString('en-US', { minimumFractionDigits: Number.isInteger(dispTotal) ? 0 : 2, maximumFractionDigits: 2 })
            : Math.round(dispTotal).toLocaleString('en-IN');
        }

        if (calcYearlyTotal) {
          if (isYearly) {
            calcYearlyTotal.classList.remove('d-none');
            if (isFixedAnnual) {
              calcYearlyTotal.textContent = isUsd
                ? 'Billed $' + annualTotal.toLocaleString('en-US', { minimumFractionDigits: Number.isInteger(annualTotal) ? 0 : 2, maximumFractionDigits: 2 }) + ' / year (12-month term)'
                : 'Billed ₹' + Math.round(annualTotal).toLocaleString('en-IN') + ' / year (12-month term)';
            } else {
              calcYearlyTotal.textContent = isUsd
                ? 'Billed $' + annualTotal.toLocaleString('en-US', { minimumFractionDigits: Number.isInteger(annualTotal) ? 0 : 2, maximumFractionDigits: 2 }) + ' / year (Save $' + annualSave.toLocaleString('en-US', { minimumFractionDigits: Number.isInteger(annualSave) ? 0 : 2, maximumFractionDigits: 2 }) + ' — 2 months free)'
                : 'Billed ₹' + Math.round(annualTotal).toLocaleString('en-IN') + ' / year (Save ₹' + Math.round(annualSave).toLocaleString('en-IN') + ' — 2 months free)';
            }
          } else {
            calcYearlyTotal.classList.remove('d-none');
            calcYearlyTotal.textContent = isFixedAnnual
              ? 'Monthly view (Annual billing: 12-month term)'
              : 'Monthly billing (Switch to Yearly for 2 months free)';
          }
        }

        if (calcPerUser) {
          var unitText = isUsd ? pkg.usdPriceDisplay : pkg.priceDisplay;
          calcPerUser.textContent = 'Base rate: ' + unitText + ' · ' + mailboxes + ' ' + (mailboxes === 1 ? unitSingLower : unitPlurLower) + ' · ' + pkg.storage;
        }
      }

      if (calcApplyBtn) {
        calcApplyBtn.setAttribute('href', '/EmailServiceEnquiry?service=' + encodeURIComponent(plat.slug) + '&package=' + encodeURIComponent(pkg.slug) + '&mailboxes=' + mailboxes + '#contact-form');
      }
    }

    if (calcCard && calcMailboxes) {
      calcPlatformSelect?.addEventListener('change', repopulateCalcPlans);
      calcPlanSelect?.addEventListener('change', updateCalculatorEstimate);
      calcMailboxes.addEventListener('input', updateCalculatorEstimate);
      updateCalculatorEstimate();
    }

    // Common Enquiry Form: dynamic Service -> Package -> Verified Price sync
    var enquiryForm = document.getElementById('sesEnquiryForm');
    if (enquiryForm) {
      var catalogEl = document.getElementById('ses-catalog-json');
      var catalog = catalogEl ? JSON.parse(catalogEl.textContent || '[]') : [];
      var serviceSelect = document.getElementById('SelectedServiceSlug');
      var packageSelect = document.getElementById('SelectedPackageSlug');
      var summaryService = document.getElementById('summary-service-name');
      var summaryPackage = document.getElementById('summary-package-name');
      var summaryPrice = document.getElementById('summary-package-price');
      var summaryPeriod = document.getElementById('summary-billing-period');
      var summaryInclusion = document.getElementById('summary-inclusion-note');

      function parseMonthlyRateNum(raw) {
        if (!raw || /custom/i.test(raw)) return 0;
        var m = String(raw).replace(/,/g, '').match(/\d+(?:\.\d+)?/);
        return m ? (parseFloat(m[0]) || 0) : 0;
      }

      function formatBillingPeriodForCurrency(svc, pkg, isUsd) {
        if (!pkg) return '';
        if (!isUsd) return pkg.billingPeriod || '';
        var rawUsd = pkg.usdPriceDisplay || pkg.priceDisplay || '';
        if (/custom/i.test(rawUsd)) return 'Tailored annual enterprise contract · Excl. taxes';
        var mRate = parseMonthlyRateNum(rawUsd);
        if (mRate <= 0) return pkg.billingPeriod || '';
        var months = (svc && svc.annualMonths > 0) ? svc.annualMonths : 10;
        var yearly = (mRate * months).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        var monthlyStr = mRate.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        if (/renews at/i.test(pkg.billingPeriod || '')) {
          return 'Renews at $' + monthlyStr + '/acc/mo · Billed $' + yearly + '/year · Excl. taxes';
        }
        if (/1-yr term/i.test(pkg.billingPeriod || '')) {
          return '1-yr term: $' + yearly + ' / year · Excl. taxes';
        }
        if (/monthly \/ annually/i.test(pkg.billingPeriod || '')) {
          return 'Billed monthly / annually · Excl. taxes';
        }
        return 'Billed $' + yearly + ' / year · Excl. taxes';
      }

      function formatInclusionForCurrency(svc, pkg, isUsd) {
        if (!pkg) return '';
        var badge = pkg.planInclusionBadge || '';
        if (!isUsd || !/renews at/i.test(badge)) return badge;
        var mRate = parseMonthlyRateNum(pkg.usdPriceDisplay || pkg.priceDisplay || '');
        if (mRate <= 0) return badge;
        var usdStr = mRate.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        return '✓ $' + usdStr + '/mo · Renews at $' + usdStr + '/acc/mo';
      }

      function updatePackageDropdownLabels(svc, isUsd) {
        if (!packageSelect || !packageSelect.options || !svc) return;
        Array.prototype.slice.call(packageSelect.options).forEach(function (opt) {
          var pkg = svc.packages.find(function (p) { return p.slug === opt.value; });
          if (!pkg) return;
          var priceText = isUsd && pkg.usdPriceDisplay ? pkg.usdPriceDisplay : pkg.priceDisplay;
          opt.textContent = pkg.name + ' (' + priceText + ')';
        });
      }

      function updateSummaryFromCatalog() {
        if (!packageSelect || !packageSelect.options) return;
        var activeSlug = serviceSelect ? serviceSelect.value : '';
        var svc = catalog.find(function (s) { return s.slug === activeSlug; }) || catalog[0];
        if (!svc) return;
        var pkg = packageSelect.value
          ? (svc.packages.find(function (p) { return p.slug === packageSelect.value; }) || svc.packages[0])
          : svc.packages[0];
        if (!pkg) return;

        var isUsd = getCurrency() === 'USD';
        updatePackageDropdownLabels(svc, isUsd);

        if (summaryService) summaryService.textContent = svc.name;
        if (summaryPackage) summaryPackage.textContent = pkg.name;
        if (summaryPrice) {
          summaryPrice.setAttribute('data-inr', pkg.priceDisplay);
          summaryPrice.setAttribute('data-usd', pkg.usdPriceDisplay || pkg.priceDisplay);
          var dispSummary = isUsd && pkg.usdPriceDisplay ? pkg.usdPriceDisplay : pkg.priceDisplay;
          summaryPrice.innerHTML = formatLeadingCurrencyHtml(dispSummary);
        }
        if (summaryPeriod) summaryPeriod.textContent = formatBillingPeriodForCurrency(svc, pkg, isUsd);
        if (summaryInclusion) summaryInclusion.textContent = formatInclusionForCurrency(svc, pkg, isUsd);
      }

      refreshEnquiryPackageCurrency = updateSummaryFromCatalog;

      function repopulatePackages() {
        if (!serviceSelect || !packageSelect || !packageSelect.options) return;
        var svc = catalog.find(function (s) { return s.slug === serviceSelect.value; });
        if (!svc) return;
        var isUsd = getCurrency() === 'USD';
        packageSelect.innerHTML = '';
        svc.packages.forEach(function (pkg, idx) {
          var opt = document.createElement('option');
          opt.value = pkg.slug;
          var priceText = isUsd && pkg.usdPriceDisplay ? pkg.usdPriceDisplay : pkg.priceDisplay;
          opt.textContent = pkg.name + ' (' + priceText + ')';
          if (idx === 0) opt.selected = true;
          packageSelect.appendChild(opt);
        });
        updateSummaryFromCatalog();
      }

      if (serviceSelect && serviceSelect.tagName === 'SELECT') {
        serviceSelect.addEventListener('change', repopulatePackages);
      }
      if (packageSelect && packageSelect.tagName === 'SELECT') {
        packageSelect.addEventListener('change', updateSummaryFromCatalog);
        updateSummaryFromCatalog();
      }
    }

    // Hybrid Email Form: Automatic Yearly Price Calculation for Primary (Google Workspace) + Selected Second Service
    var hybridJsonEl = document.getElementById('ses-hybrid-pricing-json');
    var hybridPrimaryInput = document.getElementById('HybridPrimaryMailboxes');
    var hybridSecondarySelect = document.getElementById('HybridSecondaryService');
    var hybridSecondaryInput = document.getElementById('HybridSecondaryMailboxes');
    var hybridPrimaryPriceEl = document.getElementById('hybrid-primary-yearly-price');
    var hybridPrimaryBasisEl = document.getElementById('hybrid-primary-basis');
    var hybridSecondaryLabelEl = document.getElementById('hybrid-secondary-label');
    var hybridSecondaryPriceEl = document.getElementById('hybrid-secondary-yearly-price');
    var hybridSecondaryBasisEl = document.getElementById('hybrid-secondary-basis');

    var hybridCatalog = null;
    if (hybridJsonEl) {
      try { hybridCatalog = JSON.parse(hybridJsonEl.textContent || 'null'); } catch (e) { hybridCatalog = null; }
    }

    function updateHybridEstimate() {
      if (!hybridCatalog || !hybridPrimaryInput || !hybridSecondarySelect || !hybridSecondaryInput) return;

      var isUsd = getCurrency() === 'USD';
      var primCount = Math.max(0, parseInt(hybridPrimaryInput.value, 10) || 0);
      var secCount = Math.max(0, parseInt(hybridSecondaryInput.value, 10) || 0);

      var prim = hybridCatalog.primary;
      var primUnitYearly = isUsd ? (prim.yearlyUsdPerSeat || 0) : (prim.yearlyInrPerSeat || 0);
      var primTotal = primUnitYearly * primCount;

      if (hybridPrimaryPriceEl) {
        hybridPrimaryPriceEl.innerHTML = isUsd
          ? '<span class="ses-cur-sym">$</span><span class="ses-cur-num">' + primTotal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + '</span> <span class="fs-6 fw-semibold text-secondary">/ year</span>'
          : '<span class="ses-cur-sym">₹</span><span class="ses-cur-num">' + Math.round(primTotal).toLocaleString('en-IN') + '</span> <span class="fs-6 fw-semibold text-secondary">/ year</span>';
      }
      if (hybridPrimaryBasisEl) {
        hybridPrimaryBasisEl.textContent = 'Based on ' + prim.name;
      }

      var sec = (hybridCatalog.secondaryOptions || []).find(function (s) {
        return s.slug === hybridSecondarySelect.value;
      }) || (hybridCatalog.secondaryOptions && hybridCatalog.secondaryOptions[0]);

      if (sec) {
        var secUnitYearly = isUsd ? (sec.yearlyUsdPerSeat || 0) : (sec.yearlyInrPerSeat || 0);
        var secTotal = secUnitYearly * secCount;

        if (hybridSecondaryLabelEl) {
          hybridSecondaryLabelEl.textContent = sec.name + ' Yearly Price';
        }
        if (hybridSecondaryPriceEl) {
          hybridSecondaryPriceEl.innerHTML = isUsd
            ? '<span class="ses-cur-sym">$</span><span class="ses-cur-num">' + secTotal.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + '</span> <span class="fs-6 fw-semibold text-secondary">/ year</span>'
            : '<span class="ses-cur-sym">₹</span><span class="ses-cur-num">' + Math.round(secTotal).toLocaleString('en-IN') + '</span> <span class="fs-6 fw-semibold text-secondary">/ year</span>';
        }
        if (hybridSecondaryBasisEl) {
          hybridSecondaryBasisEl.textContent = 'Based on ' + sec.name;
        }
      }
    }

    if (hybridCatalog) {
      ['input', 'change', 'keyup'].forEach(function (evt) {
        hybridPrimaryInput?.addEventListener(evt, updateHybridEstimate);
        hybridSecondaryInput?.addEventListener(evt, updateHybridEstimate);
      });
      hybridSecondarySelect?.addEventListener('change', updateHybridEstimate);
      updateHybridEstimate();
    }

    // Email Migration Form: Live Mailbox Tier Pricing Display (INR & USD)
    var migTierSelect = document.getElementById('MigrationMailboxTier');
    var migPriceDisplay = document.getElementById('migration-tier-price');
    var migTierLabel = document.getElementById('migration-tier-label');
    if (migTierSelect && migPriceDisplay) {
      var tierMap = {
        '1-10 Mailboxes : Rs. 5,000': { range: '1-10 Mailboxes', inrNum: '5,000', usdNum: '60' },
        '10-25 Mailboxes : Rs. 7,500': { range: '10-25 Mailboxes', inrNum: '7,500', usdNum: '90' },
        '10-50 Mailboxes : Rs. 10,000': { range: '10-50 Mailboxes', inrNum: '10,000', usdNum: '120' },
        '50+ Mailboxes : Rs. 15,000': { range: '50+ Mailboxes', inrNum: '15,000', usdNum: '180' }
      };
      var updateMigrationTierPrice = function () {
        var isUsd = getCurrency() === 'USD';
        var sym = isUsd ? '$' : '₹';

        Array.prototype.slice.call(migTierSelect.options).forEach(function (opt) {
          var optInfo = tierMap[opt.value];
          if (!optInfo) return;
          opt.textContent = optInfo.range + ' : ' + sym + (isUsd ? optInfo.usdNum : optInfo.inrNum);
        });

        var val = migTierSelect.value || '';
        var info = tierMap[val];
        var dispNum = info ? (isUsd ? info.usdNum : info.inrNum) : '';
        migPriceDisplay.innerHTML = info
          ? '<span class="ses-cur-sym">' + sym + '</span><span class="ses-cur-num">' + dispNum + '</span>'
          : 'Select mailbox range';
        if (migTierLabel) {
          migTierLabel.textContent = info
            ? info.range + ' : ' + sym + dispNum + ' (Applies across all supported email services)'
            : 'Applies across all supported email services';
        }
      };
      refreshMigrationTierCurrency = updateMigrationTierPrice;
      migTierSelect.addEventListener('change', updateMigrationTierPrice);
      updateMigrationTierPrice();
    }

    // Email Management Page: Select Essential / Business / Complete buttons auto-select Support Level
    var mgmtSupportSelect = document.getElementById('ManagementSupportLevel');
    if (mgmtSupportSelect) {
      document.querySelectorAll('[data-management-tier]').forEach(function (btn) {
        btn.addEventListener('click', function () {
          var tier = btn.getAttribute('data-management-tier');
          if (tier) {
            mgmtSupportSelect.value = tier;
          }
        });
      });
    }
  });
})();
