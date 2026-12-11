/**
 * SILA — 3D Interactive Presentation Controller
 * Controls: Arrow Keys / Space, F (Fullscreen), O (3D Overview), N (Speaker Notes + 6m Timer), Click Mockup (Zoom)
 */
(function () {
  const SLIDE_META = [
    {
      num: '01',
      title: 'SILA — Egypt’s B2B Apparel Supply-Chain OS',
      category: 'Business · Hook',
      badgeClass: 'business',
      pace: '~30 ثانية',
      notesTitle: 'الافتتاحية والـ Hook (شريحة 1)',
      script:
`السلام عليكم يا دكاترة ويا مهندسين، منورينا النهارده.
إحنا بنقدّم لكم "صِلة — SILA"، نظام تشغيل B2B موحّد لسلسلة توريد الملابس في مصر.

الفكرة ببساطة: في مصر، سوق الملابس ضخم جداً، لكن فيه فجوة كبيرة بين 3 أطراف أساسيين: البراندات، المصانع، وموردين الخامات.
النهارده في 6 دقايق بس، هوريكم الأول الـ Business Value وإزاي SILA بتكسب، وبعدها ندخل في الهندسة الحقيقية تحت الكود: الـ Architecture، الـ Concurrency، الـ 38 Test، والـ Docker + Swagger اللي هنشغّلهم لايف قدامكم.`,
      cue: '💡 نصيحة: ابص للجنة بثقة، ابتسم، وخلي انتقالك للشريحة 2 سريع ومباشر.'
    },
    {
      num: '02',
      title: 'The Real Market Pain in Egyptian Fashion B2B',
      category: 'Business · Problem',
      badgeClass: 'business',
      pace: '~35 ثانية',
      notesTitle: 'المشكلة الحقيقية في السوق المصري (شريحة 2)',
      script:
`أي حد عنده براند ملابس في مصر أو بيشتغل في مصنع في العاشر أو المحلة، عارف إن الشغل النهارده ماشي إزاي:
مكالمات تليفون، جروبات واتساب متفرقة، وفويس نوتس!

ده بيخلّق 4 مشاكل قاتلة:
1) مفيش ثقة قانونية — مين بجد مصنع ومين سمسار؟
2) المخزون بيضرب (Stock Mismatch) — المورد يبيع نفس القماش لاتنين في نفس الوقت.
3) التفاوض على السعر ومدة التسليم بيضيع في الشات، ومحدش عارف آخر اتفاق كان على كام.
4) مفيش تاريخ أو Audit Trail لأي أوردر ولا تغيير أسعار.

عشان كده عملنا SILA.`,
      cue: '💡 نصيحة: ركّز على كلمة "واتساب ومكالمات" و "Stock Mismatch" لأن ده بيفتح الطريق للـ Concurrency في شريحة 8.'
    },
    {
      num: '03',
      title: 'The SILA Solution & Live Product Showcase',
      category: 'Business · Product',
      badgeClass: 'business',
      pace: '~40 ثانية',
      notesTitle: 'الحل واستعراض المنصة الحقيقية (شريحة 3)',
      script:
`دي الواجهة الحقيقية لمنصة SILA — شغالة بالكامل لغتين: إنجليزي وعربي مصري طبيعي مع دعم RTL كامل بضغطة زر.

SILA بتفصل البيزنس لمسارين واضحين عشان الدنيا متتلخبطش:
• المسار الأول: كتالوج الخامات وأوردرات الشراء المباشر (Material Orders) بخصم مخزون لحظي وآمن.
• المسار التاني: طلبات التصنيع (Manufacturing Requests) بين البراند والمصنع بنظام عروض مضادة (Counter-Offers) محفوظة جولة بجولة.

وكل شركة قبل ما تشتغل لازم ترفع ورقها القانوني (سجل تجاري وبطاقة ضريبية) والأدمن يوثّقها الأول.`,
      cue: '💡 نصيحة: تقدر تضغط على السكرين شوت عشان تكبّرها قدام اللجنة لو حد حابب يشوف تفاصيل الصفحة.'
    },
    {
      num: '04',
      title: 'The 4-Role Ecosystem & Priority Visibility',
      category: 'Business · Ecosystem',
      badgeClass: 'business',
      pace: '~40 ثانية',
      notesTitle: 'الـ 4 أدوار وأولوية الظهور PRO (شريحة 4)',
      script:
`المنصة مبنية على 4 أدوار كل دور ليه شاشاته وصلاحياته المحددة:
• البراند (Brand): يشتري خامات ويبعت طلبات تصنيع ويتفاوض مع المصانع.
• المصنع (Factory): يستقبل طلبات التصنيع، يبعت Counter-Offers، ويقدر هو كمان يشتري خامات من الموردين.
• المورد (Supplier): يعرض خاماته بالمخزون الحقيقي ويأكّد أو يرفض الأوردرات.
• الأدمن (Admin): يوثّق الشركات القانونية ويراجع طلبات ترقية الباقات.

وبصّوا هنا على السكرين شوت الحقيقية لكتالوج الخامات: الموردين اللي على باقة PRO بيظهروا في أول النتايج بشارة ★ PRO الذهبية أوتوماتيك!`,
      cue: '💡 نصيحة: شاور على شارة ★ PRO الذهبية في السكرين شوت عشان تربطها فوراً بشريحة الـ Monetization اللي جاية.'
    },
    {
      num: '05',
      title: 'Business Model & Freemium SaaS Monetization',
      category: 'Business · Revenue',
      badgeClass: 'business',
      pace: '~45 ثانية',
      notesTitle: 'نموذج الربح والباقات (شريحة 5)',
      script:
`السؤال الأهم في أي مشروع B2B: الموقع هيكسب إزاي؟
إحنا اختارنا نموذج Freemium SaaS Subscriptions بدل العمولة على كل صفقة — وده قرار بيزنس مدروس:
في السوق المصري، لو فرضت عمولة على الصفقة، البراند والمصنع هيتعرفوا على المنصة ويكمّلوا براها (Disintermediation).
لكن مع باقات الاشتراك (Free مجاناً بحد 3 خامات أو 3 طلبات، Pro بـ 499 ج.م/شهر غير محدود + شارة PRO + أولوية بحث، و Enterprise بـ 1,299 ج.م/شهر):
الشركات بتدفع عشان التوسّع والظهور الأول!

وكمان خلينا الدفع واقعي للسوق المصري بدون تعقيد بوابات دفع: اليوزر يبعت رقم تحويل InstaPay أو بنكي، والأدمن يفعّل الباقة بضغطة زر زي ما باين في الشاشتين الحقيقيين دول، ويوصل لليوزر إشعار فوري.`,
      cue: '💡 نصيحة: قوّل كلمة "Disintermediation" بثقة، اللجنة بتحب جداً لما تشوف تفكير Business ناضج مش كود وبس!'
    },
    {
      num: '06',
      title: 'System Architecture & Tech Stack',
      category: 'Technical · Architecture',
      badgeClass: 'technical',
      pace: '~40 ثانية',
      notesTitle: 'المعمارية والتقنيات المستخدمة (شريحة 6)',
      script:
`ندخل دلوقتي على الشق الهندسي.
SILA مبني على Layered Monolith Hybrid بـ ASP.NET Core 10 و EF Core 10 و SQL Server 2022:
• Presentation Layer: بتجمع بين Razor MVC للويب + طبقة REST APIs تحت /api/ موثّقة بـ Swagger UI.
• Business Logic Layer: فيها 10 Domain Services معزولين بـ Interfaces — والاتنين (MVC و REST API) بينادوا نفس الـ Services، فمفيش أي تكرار منطق.
• Data Layer: ApplicationDbContext فوق ASP.NET Identity بـ 11 Entity، و Fluent API كاملة.

وليه اخترنا Monolith مش Microservices؟ لأن أوردرات المخزون محتاجة ACID Transactions حقيقية في قاعدة بيانات واحدة، بدون تعقيد Distributed Transactions، وفي نفس الوقت طبقة الـ API جاهزة لو حبينا نربط Mobile App بكرة.`,
      cue: '💡 نصيحة: شاور على الرسم المتحرك للطبقات (Presentation → 10 Services → EF Core → SQL Server).'
    },
    {
      num: '07',
      title: 'Clean Code, Design Patterns & Security',
      category: 'Technical · Engineering',
      badgeClass: 'technical',
      pace: '~40 ثانية',
      notesTitle: 'جودة الكود والأمان والـ Patterns (شريحة 7)',
      script:
`اهتمينا إن الكود يطلع بمستوى Production فعلي مش مشروع تخرج عادي:
• الأمان على مستويين: مش بس [Authorize(Roles)]، كمان عملنا IOwnershipService لمنع ثغرة IDOR — يعني لو مورد غيّر رقم الخامة في الـ URL لخامة مورد تاني، السيستم يرفضه فوراً بـ 403 Forbid.
• حماية 100% ضد CSRF بـ [ValidateAntiForgeryToken] على كل POST Action، و Zero SQL Injection لأن كل الاستعلامات Parameterized عبر EF Core.
• عمرنا ما بنبعت Database Entity مباشرة — كله عبر ViewModels و DTOs.
• ومفيش Hard Delete لأي خامة مرتبطة بأوردر (Soft Delete + DeleteBehavior.Restrict) مع Audit Trail كامل في StatusHistory و StockMovement.
• والنتيجة: 0 أخطاء و 0 تحذيرات C# Compiler.`,
      cue: '💡 نصيحة: اذكر أرقام الشريط السفلي (10 Services، 988 مفتاح ترجمة، 100% CSRF، 0 Warnings).'
    },
    {
      num: '08',
      title: 'Hardest Challenge: 3-Layer Anti-Overselling & 38 Tests',
      category: 'Technical · Concurrency',
      badgeClass: 'technical',
      pace: '~45 ثانية',
      notesTitle: 'أصعب تحدي هندسي: منع الـ Overselling والـ 38 Test (شريحة 8)',
      script:
`أصعب تحدي هندسي في أي نظام مخزون: لو عندي 50 متر قماش، وأوردرين طلبوا 40 متر في نفس اللحظة — إزاي نمنع إن المخزون يبقى سالب (-30)؟

حليناها بـ 3 خطوط دفاع جوا MaterialOrderService.ConfirmOrderAsync:
1) Database Transaction ذرية (BeginTransactionAsync): الفحص + الخصم + تسجيل StockMovement + تأكيد الأوردر كله يا ينجح سوا يا يتعمله Rollback.
2) Optimistic Concurrency بعمود RowVersion في SQL Server: أول أوردر يغيّر الـ RowVersion، والتاني يرمي DbUpdateConcurrencyException فبيتعمله Rollback آمن فوراً.
3) SQL Check Constraint ([AvailableQuantity] >= 0) جوا الداتابيز نفسها كخط دفاع أخير.

وفوق ده، بنحفظ Price Snapshots في كل سطر أوردر عشان الفواتير القديمة متتغيرش لو السعر زاد.
ومش كلام نظري — متغطي بـ 38 Automated xUnit Test شغالين وناجحين 100%، منهم اختبارات Concurrency و IDOR و Subscription Quotas.`,
      cue: '💡 نصيحة: دي أقوى شريحة تقنية عندك! اتكلم فيها بهدوء وثقة لأن ده شغل Senior Engineers.'
    },
    {
      num: '09',
      title: 'DevOps, Docker Compose & Live Swagger APIs',
      category: 'Technical · DevOps',
      badgeClass: 'technical',
      pace: '~40 ثانية',
      notesTitle: 'الـ Docker Compose والـ Swagger (شريحة 9)',
      script:
`عشان المشروع يشتغل على أي جهاز في ثواني من غير مشاكل "كان شغال على جهازي"، عملنا Full Containerization:
• Multi-Stage Dockerfile بيبني بـ .NET 10 SDK ويشغّل على ASP.NET 10 Runtime الأخف والأأمن.
• ملف docker-compose.yml واحد بيشغّل كونتينر sila-web (بورت 8080) وكونتينر sila-db (SQL Server 2022) جوا شبكة خاصة sila-network مع Persistent Volumes.
• وحلينا مشكلة إن SQL Server بياخد وقت عشان يقوم بطريقتين: Healthcheck في Compose + Retry Loop في Program.cs بتطبّق الـ Migrations والـ Demo Seed أوتوماتيك.

وعلى اليمين السكرين شوت الحقيقية لـ Swagger UI شغال حتى في Production mode، فيه كل الـ REST Endpoints بتاعتنا جاهزة للتجربة.`,
      cue: '💡 نصيحة: شاور على /api/health و /api/plans في صورة Swagger — هتفتحهم لايف بعد ثواني!'
    },
    {
      num: '10',
      title: 'Live Demo Roadmap & Q&A Launchpad',
      category: 'Live Demo · Launch',
      badgeClass: 'demo',
      pace: '~25 ثانية',
      notesTitle: 'الانتقال للـ Live Demo والأسئلة (شريحة 10)',
      script:
`كده خلّصنا العرض في أقل من 6 دقايق — ويلا نشوف كل الكلام ده شغال لايف دلوقتي في 3 دقايق:
1) نشوف الكونتينرز شغالة ونجرب Swagger (/api/health و /api/plans).
2) ندخل بحساب براند على باقة Free (brand1@sila.com)، نشوف شريط الـ Quota، ونبعت طلب ترقية لـ PRO.
3) ندخل بحساب الأدمن (admin@sila.com)، نوافق على الترقية بضغطة زر، ونشوف الباقة والإشعار وشارة ★ PRO اتفعّلوا لحظياً.
4) بعدها تحت أمركم في مراجعة الكود و Git وأي سؤال من اللجنة. شكراً ليكم!`,
      cue: '🚀 يلا افتح المتصفح على localhost:8080 و /swagger وابدأ الـ Demo بثقة!'
    }
  ];

  const slides = Array.from(document.querySelectorAll('.slide'));
  const totalSlides = slides.length;
  let current = 0;

  const progressFill = document.getElementById('progressFill');
  const slideCounter = document.getElementById('slideCounter');
  const topTrackPill = document.getElementById('topTrackPill');
  const overviewModal = document.getElementById('overviewModal');
  const overviewGrid = document.getElementById('overviewGrid');
  const notesDrawer = document.getElementById('notesDrawer');
  const notesSlideTag = document.getElementById('notesSlideTag');
  const notesTitle = document.getElementById('notesTitle');
  const notesScript = document.getElementById('notesScript');
  const notesCue = document.getElementById('notesCue');
  const lightbox = document.getElementById('lightbox');
  const lightboxImg = document.getElementById('lightboxImg');
  const lightboxCaption = document.getElementById('lightboxCaption');

  // Build 3D Overview Grid cards dynamically
  function buildOverview() {
    if (!overviewGrid) return;
    overviewGrid.innerHTML = SLIDE_META.map((m, idx) => `
      <div class="overview-card ${idx === current ? 'current' : ''}" data-jump="${idx}">
        <div class="ov-num">SLIDE ${m.num} · ${m.pace}</div>
        <div class="ov-title">${m.title}</div>
        <div class="ov-cat">${m.category}</div>
      </div>
    `).join('');

    overviewGrid.querySelectorAll('.overview-card').forEach(card => {
      card.addEventListener('click', () => {
        const idx = Number(card.dataset.jump);
        goToSlide(idx);
        toggleOverview(false);
      });
    });
  }

  // Animate numeric counters inside active slide
  function animateCounters(slideEl) {
    const counters = slideEl.querySelectorAll('[data-count]');
    counters.forEach(el => {
      const target = Number(el.dataset.count);
      const suffix = el.dataset.suffix || '';
      const prefix = el.dataset.prefix || '';
      const duration = 900;
      const start = performance.now();

      function step(now) {
        const t = Math.min(1, (now - start) / duration);
        const eased = 1 - Math.pow(1 - t, 3);
        const val = Math.round(target * eased);
        el.textContent = `${prefix}${val}${suffix}`;
        if (t < 1) requestAnimationFrame(step);
      }
      requestAnimationFrame(step);
    });
  }

  function updateSpeakerNotes(idx) {
    const m = SLIDE_META[idx];
    if (!m) return;
    if (notesSlideTag) notesSlideTag.textContent = `شريحة ${m.num} / ${totalSlides} · ${m.pace}`;
    if (notesTitle) notesTitle.textContent = m.notesTitle;
    if (notesScript) notesScript.textContent = m.script;
    if (notesCue) notesCue.textContent = m.cue;
  }

  function goToSlide(index) {
    const clamped = Math.max(0, Math.min(totalSlides - 1, index));
    current = clamped;

    slides.forEach((s, i) => {
      s.classList.remove('active', 'prev');
      if (i === current) {
        s.classList.add('active');
      } else if (i < current) {
        s.classList.add('prev');
      }
    });

    if (progressFill) {
      progressFill.style.width = `${((current + 1) / totalSlides) * 100}%`;
    }
    if (slideCounter) {
      slideCounter.innerHTML = `<strong>${String(current + 1).padStart(2, '0')}</strong> / ${String(totalSlides).padStart(2, '0')}`;
    }

    const meta = SLIDE_META[current];
    if (topTrackPill && meta) {
      topTrackPill.textContent = meta.category;
      topTrackPill.className = `track-pill ${meta.badgeClass}`;
    }

    if (window.SilaScene3D) {
      window.SilaScene3D.setSlide(current);
    }

    animateCounters(slides[current]);
    updateSpeakerNotes(current);

    if (overviewGrid) {
      overviewGrid.querySelectorAll('.overview-card').forEach((c, i) => {
        c.classList.toggle('current', i === current);
      });
    }
  }

  function nextSlide() { if (current < totalSlides - 1) goToSlide(current + 1); }
  function prevSlide() { if (current > 0) goToSlide(current - 1); }

  // Toggle Overlays
  function toggleOverview(force) {
    const shouldOpen = typeof force === 'boolean' ? force : !overviewModal.classList.contains('open');
    overviewModal.classList.toggle('open', shouldOpen);
    document.getElementById('btnOverview')?.classList.toggle('active', shouldOpen);
  }

  function toggleNotes(force) {
    const shouldOpen = typeof force === 'boolean' ? force : !notesDrawer.classList.contains('open');
    notesDrawer.classList.toggle('open', shouldOpen);
    document.getElementById('btnNotes')?.classList.toggle('active', shouldOpen);
  }

  function toggleFullscreen() {
    if (!document.fullscreenElement) {
      document.documentElement.requestFullscreen?.().catch(() => {});
    } else {
      document.exitFullscreen?.().catch(() => {});
    }
  }

  function openLightbox(src, caption) {
    if (!lightbox || !lightboxImg) return;
    lightboxImg.src = src;
    lightboxImg.alt = caption || 'SILA Screenshot';
    if (lightboxCaption) lightboxCaption.textContent = caption || '';
    lightbox.classList.add('open');
  }

  function closeLightbox() {
    lightbox?.classList.remove('open');
  }

  // Interactive 3D Mouse-Parallax Tilt on Mockups
  document.querySelectorAll('.mockup-3d').forEach(mockup => {
    const baseTilt = mockup.classList.contains('tilt-right') ? 5 : -5;
    mockup.addEventListener('mousemove', (e) => {
      const rect = mockup.getBoundingClientRect();
      const x = (e.clientX - rect.left) / rect.width - 0.5;
      const y = (e.clientY - rect.top) / rect.height - 0.5;
      const rotY = x * 14;
      const rotX = -y * 10;
      mockup.style.transform = `rotateY(${rotY.toFixed(2)}deg) rotateX(${rotX.toFixed(2)}deg) translateZ(12px)`;
    });

    mockup.addEventListener('mouseleave', () => {
      mockup.style.transform = `rotateY(${baseTilt}deg) rotateX(3deg)`;
    });

    mockup.addEventListener('click', () => {
      const img = mockup.querySelector('img');
      if (img) {
        openLightbox(img.getAttribute('src'), mockup.dataset.caption || img.alt);
      }
    });
  });

  lightbox?.addEventListener('click', closeLightbox);

  // 6-Minute Pitch Countdown Timer inside Notes Drawer
  let timerSeconds = 360; // 6:00
  let timerInterval = null;
  const timerDisplay = document.getElementById('timerDisplay');
  const btnTimerToggle = document.getElementById('btnTimerToggle');
  const btnTimerReset = document.getElementById('btnTimerReset');

  function renderTimer() {
    if (!timerDisplay) return;
    const negative = timerSeconds < 0;
    const abs = Math.abs(timerSeconds);
    const mins = Math.floor(abs / 60);
    const secs = abs % 60;
    timerDisplay.textContent = `${negative ? '-' : ''}${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
    timerDisplay.classList.toggle('overtime', negative);
  }

  btnTimerToggle?.addEventListener('click', () => {
    if (timerInterval) {
      clearInterval(timerInterval);
      timerInterval = null;
      btnTimerToggle.textContent = 'Start';
    } else {
      timerInterval = setInterval(() => {
        timerSeconds--;
        renderTimer();
      }, 1000);
      btnTimerToggle.textContent = 'Pause';
    }
  });

  btnTimerReset?.addEventListener('click', () => {
    clearInterval(timerInterval);
    timerInterval = null;
    timerSeconds = 360;
    if (btnTimerToggle) btnTimerToggle.textContent = 'Start';
    renderTimer();
  });

  // HUD Button Wiring
  document.getElementById('btnPrev')?.addEventListener('click', prevSlide);
  document.getElementById('btnNext')?.addEventListener('click', nextSlide);
  document.getElementById('btnOverview')?.addEventListener('click', () => toggleOverview());
  document.getElementById('btnCloseOverview')?.addEventListener('click', () => toggleOverview(false));
  document.getElementById('btnNotes')?.addEventListener('click', () => toggleNotes());
  document.getElementById('btnFullscreen')?.addEventListener('click', toggleFullscreen);

  // Keyboard Controls
  window.addEventListener('keydown', (e) => {
    if (e.target && ['INPUT', 'TEXTAREA'].includes(e.target.tagName)) return;

    if (e.key === 'Escape') {
      if (lightbox?.classList.contains('open')) return closeLightbox();
      if (overviewModal?.classList.contains('open')) return toggleOverview(false);
      if (notesDrawer?.classList.contains('open')) return toggleNotes(false);
      return;
    }

    if (lightbox?.classList.contains('open')) return;

    switch (e.key) {
      case 'ArrowRight':
      case 'PageDown':
      case ' ':
        e.preventDefault();
        if (!overviewModal.classList.contains('open')) nextSlide();
        break;
      case 'ArrowLeft':
      case 'PageUp':
        e.preventDefault();
        if (!overviewModal.classList.contains('open')) prevSlide();
        break;
      case 'Home':
        goToSlide(0);
        break;
      case 'End':
        goToSlide(totalSlides - 1);
        break;
      case 'o':
      case 'O':
        toggleOverview();
        break;
      case 'n':
      case 'N':
        toggleNotes();
        break;
      case 'f':
      case 'F':
        toggleFullscreen();
        break;
    }
  });

  // Mouse Wheel Navigation (debounced, ignored inside scrollable notes drawer)
  let wheelLock = false;
  window.addEventListener('wheel', (e) => {
    if (overviewModal.classList.contains('open') || lightbox.classList.contains('open')) return;
    if (notesDrawer.contains(e.target)) return;
    if (wheelLock || Math.abs(e.deltaY) < 28) return;
    wheelLock = true;
    if (e.deltaY > 0) nextSlide();
    else prevSlide();
    setTimeout(() => { wheelLock = false; }, 650);
  }, { passive: true });

  // Touch Swipe Navigation
  let touchStartX = 0;
  window.addEventListener('touchstart', (e) => {
    touchStartX = e.changedTouches[0].clientX;
  }, { passive: true });

  window.addEventListener('touchend', (e) => {
    const dx = e.changedTouches[0].clientX - touchStartX;
    if (Math.abs(dx) > 55) {
      if (dx < 0) nextSlide();
      else prevSlide();
    }
  }, { passive: true });

  // Initialize
  buildOverview();
  renderTimer();
  goToSlide(0);
})();
