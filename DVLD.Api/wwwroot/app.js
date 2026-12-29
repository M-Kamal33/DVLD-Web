'use strict';

const words = {
  home: ['الرئيسية', 'Home'], people: ['الأشخاص', 'People'], applications: ['طلبات الرخص', 'Applications'],
  licenses: ['الرخص', 'Licenses'], drivers: ['السائقون', 'Drivers'], international: ['الرخص الدولية', 'International'],
  detained: ['الرخص المحجوزة', 'Detained'], users: ['المستخدمون', 'Users'], login: ['تسجيل الدخول', 'Sign in'],
  logout: ['خروج', 'Sign out'], userName: ['اسم المستخدم', 'User name'], password: ['كلمة المرور', 'Password'],
  add: ['إضافة', 'Add'], save: ['حفظ', 'Save'], cancel: ['إلغاء', 'Cancel'], edit: ['تعديل', 'Edit'],
  remove: ['حذف', 'Delete'], open: ['فتح', 'Open'], search: ['بحث', 'Search'], done: ['تم', 'Done'],
  sure: ['هل أنت متأكد؟', 'Are you sure?'], empty: ['لا توجد بيانات', 'No data'],
  nationalNo: ['الرقم الوطني', 'National no.'], firstName: ['الاسم الأول', 'First name'], secondName: ['الاسم الثاني', 'Second name'],
  thirdName: ['الاسم الثالث', 'Third name'], lastName: ['اسم العائلة', 'Last name'], dateOfBirth: ['تاريخ الميلاد', 'Date of birth'],
  gendor: ['الجنس', 'Gender'], male: ['ذكر', 'Male'], female: ['أنثى', 'Female'], address: ['العنوان', 'Address'],
  phone: ['الهاتف', 'Phone'], email: ['البريد', 'Email'], country: ['الجنسية', 'Nationality'], personId: ['رقم الشخص', 'Person ID'],
  licenseClass: ['فئة الرخصة', 'License class'], newApplication: ['طلب جديد', 'New application'],
  application: ['الطلب', 'Application'], status: ['الحالة', 'Status'], passedTests: ['الاختبارات المجتازة', 'Passed tests'],
  test1: ['اختبار النظر', 'Vision test'], test2: ['الاختبار النظري', 'Written test'], test3: ['الاختبار العملي', 'Street test'],
  date: ['التاريخ', 'Date'], schedule: ['حجز موعد', 'Schedule'], pass: ['ناجح', 'Passed'], fail: ['راسب', 'Failed'],
  notes: ['ملاحظات', 'Notes'], issue: ['إصدار الرخصة', 'Issue license'], cancelApplication: ['إلغاء الطلب', 'Cancel application'],
  licenseId: ['رقم الرخصة', 'License ID'], renew: ['تجديد', 'Renew'], lost: ['بدل فاقد', 'Replace lost'],
  damaged: ['بدل تالف', 'Replace damaged'], detain: ['حجز', 'Detain'], release: ['فك الحجز', 'Release'],
  issueInternational: ['إصدار رخصة دولية', 'Issue international'], fine: ['الغرامة', 'Fine'], active: ['فعالة', 'Active'],
  activate: ['تفعيل', 'Activate'], deactivate: ['تعطيل', 'Deactivate'], changePassword: ['تغيير كلمة المرور', 'Change password'],
  currentPassword: ['كلمة المرور الحالية', 'Current password'], newPassword: ['كلمة المرور الجديدة', 'New password'],
  offline: ['تعذر الاتصال بالخادم', 'Cannot reach the server'], tooMany: ['محاولات كثيرة، انتظر دقيقة', 'Too many attempts, wait a minute'],
  badLogin: ['بيانات الدخول غير صحيحة', 'Wrong user name or password']
};

let lang = 'ar';
try { lang = localStorage.getItem('lang') || 'ar'; } catch { /* storage may be blocked */ }
let me = null;
const t = key => words[key] ? words[key][lang === 'ar' ? 0 : 1] : key;
const $ = id => document.getElementById(id);

// Column and property names that come from the database, keyed in lower case.
const names = {
  personid: 'رقم الشخص', nationalno: 'الرقم الوطني', firstname: 'الاسم الأول', secondname: 'الاسم الثاني',
  thirdname: 'الاسم الثالث', lastname: 'اسم العائلة', fullname: 'الاسم الكامل', dateofbirth: 'تاريخ الميلاد',
  gendor: 'الجنس', gendorcaption: 'الجنس', address: 'العنوان', phone: 'الهاتف', email: 'البريد', countryname: 'الجنسية',
  imagepath: 'مسار الصورة', userid: 'رقم المستخدم', username: 'اسم المستخدم', isactive: 'فعال', driverid: 'رقم السائق',
  createddate: 'تاريخ الإنشاء', numberofactivelicenses: 'الرخص الفعالة', licenseid: 'رقم الرخصة',
  applicationid: 'رقم الطلب', classname: 'فئة الرخصة', licenseclass: 'رقم الفئة', issuedate: 'تاريخ الإصدار',
  expirationdate: 'تاريخ الانتهاء', notes: 'ملاحظات', paidfees: 'الرسوم', issuereasontext: 'سبب الإصدار',
  isdetained: 'محجوزة', localdrivinglicenseapplicationid: 'رقم الطلب', applicationdate: 'تاريخ الطلب',
  passedtestcount: 'الاختبارات المجتازة', status: 'الحالة', testappointmentid: 'رقم الموعد',
  appointmentdate: 'تاريخ الموعد', islocked: 'مقفل', internationallicenseid: 'رقم الرخصة الدولية',
  issuedusinglocallicenseid: 'رقم الرخصة المحلية', detainid: 'رقم الحجز', detaindate: 'تاريخ الحجز',
  isreleased: 'تم فك الحجز', finefees: 'الغرامة', releasedate: 'تاريخ فك الحجز', releaseapplicationid: 'رقم طلب الفك'
};
const column = key => (lang === 'ar' && names[key.toLowerCase()]) || key;

// Text is always added as text nodes, so data from the database is never read as HTML.
function h(tag, attrs = {}, ...children) {
  const el = document.createElement(tag);
  for (const [k, v] of Object.entries(attrs)) {
    if (k.startsWith('on')) el.addEventListener(k.slice(2), v);
    else if (v !== false && v != null) el.setAttribute(k, v === true ? '' : v);
  }
  el.append(...children.flat(Infinity).filter(c => c != null && c !== false));
  return el;
}

function toast(message, bad) {
  const el = $('toast');
  el.textContent = message;
  el.className = bad ? 'bad' : '';
  el.hidden = false;
  clearTimeout(toast.timer);
  toast.timer = setTimeout(() => { el.hidden = true; }, 4000);
}

async function api(path, method = 'GET', body) {
  let res;
  try {
    res = await fetch('/api' + path, {
      method, credentials: 'same-origin',
      headers: body ? { 'Content-Type': 'application/json' } : {},
      body: body ? JSON.stringify(body) : undefined
    });
  } catch { throw new Error(t('offline')); }
  if (res.status === 401 && path !== '/auth/login') { me = null; showLogin(); }
  const text = await res.text();
  let data = null;
  try { data = text ? JSON.parse(text) : null; } catch { /* not JSON */ }
  if (!res.ok) {
    if (res.status === 429) throw new Error(t('tooMany'));
    if (res.status === 401) throw new Error(t('badLogin'));
    throw new Error(data?.error || data?.title || 'Error ' + res.status);
  }
  return data;
}

// Runs an action, shows the outcome and keeps the button from being pressed twice.
async function run(button, action) {
  if (button) button.disabled = true;
  try { await action(); } catch (e) { toast(e.message, true); }
  finally { if (button) button.disabled = false; }
}

const btn = (label, action, cls) => h('button', { type: 'button', class: cls, onclick: e => run(e.target, action) }, label);
const act = async (path, method, body, then) => { await api(path, method, body); toast(t('done')); await then(); };
const confirmed = () => window.confirm(t('sure'));

const show = v => v === true ? '✓' : v === false ? '✗' : v == null ? '' :
  /^\d{4}-\d\d-\d\dT/.test(v) ? v.slice(0, 16).replace('T', ' ') : String(v);

function table(rows, actions) {
  if (!rows.length) return h('p', {}, t('empty'));
  const cols = Object.keys(rows[0]);
  const body = h('tbody');
  const fill = filter => body.replaceChildren(...rows
    .filter(r => cols.some(c => show(r[c]).toLowerCase().includes(filter)))
    .map(r => h('tr', {}, cols.map(c => h('td', {}, show(r[c]))), actions && h('td', {}, actions(r)))));
  fill('');
  return h('div', {},
    h('div', { class: 'bar' }, h('input', { type: 'search', placeholder: t('search'), oninput: e => fill(e.target.value.toLowerCase()) })),
    h('div', { class: 'scroll' }, h('table', {},
      h('thead', {}, h('tr', {}, cols.map(c => h('th', {}, column(c))), actions && h('th'))), body)));
}

function field(name, props = {}, options) {
  const control = options
    ? h('select', { name, ...props }, options.map(([v, label]) => h('option', { value: v }, label)))
    : h('input', { name, ...props });
  if (props.value != null) control.value = props.value;
  return h('label', {}, t(props.label || name), control);
}

function form(fields, submit, extra) {
  return h('form', {
    class: 'grid',
    onsubmit: e => {
      e.preventDefault();
      run(e.submitter, () => submit(Object.fromEntries(new FormData(e.target))));
    }
  }, fields, h('div', { class: 'end' }, h('button', {}, t('save')), extra));
}

function popup(title, content) {
  const d = $('dialog');
  d.replaceChildren(h('h2', {}, title), content,
    h('p', {}, h('button', { type: 'button', class: 'ghost', onclick: () => d.close() }, t('cancel'))));
  d.showModal();
}
const closePopup = () => $('dialog').close();

async function personForm(id) {
  const [countries, p] = await Promise.all([api('/countries'), id ? api('/people/' + id) : {}]);
  const need = { required: true };
  popup(id ? t('edit') : t('add'), form([
    field('nationalNo', { ...need, maxlength: 20, value: p.nationalNo }),
    ...['firstName', 'secondName', 'thirdName', 'lastName'].map(n =>
      field(n, { required: n !== 'thirdName', maxlength: 20, value: p[n] })),
    field('dateOfBirth', { ...need, type: 'date', value: p.dateOfBirth?.slice(0, 10) }),
    field('gendor', { value: p.gendor ?? 0 }, [[0, t('male')], [1, t('female')]]),
    field('nationalityCountryId', { label: 'country', value: p.nationalityCountryID ?? 90 },
      countries.map(c => [c.CountryID, c.CountryName])),
    field('phone', { ...need, maxlength: 20, value: p.phone }),
    field('email', { type: 'email', maxlength: 50, value: p.email }),
    field('address', { ...need, maxlength: 500, value: p.address })
  ], async v => {
    await api(id ? '/people/' + id : '/people', id ? 'PUT' : 'POST',
      { ...v, gendor: Number(v.gendor), nationalityCountryId: Number(v.nationalityCountryId) });
    closePopup(); toast(t('done')); route();
  }));
}

const pages = {
  async home() {
    const items = [['people', '/people'], ['applications', '/local-applications'], ['drivers', '/drivers'], ['detained', '/detained-licenses']];
    const data = await Promise.all(items.map(([, path]) => api(path)));
    return [h('h1', {}, t('home')), h('div', { class: 'stats' }, items.map(([key], i) =>
      h('a', { href: '#' + key, class: 'card' }, t(key),
        h('b', {}, key === 'detained' ? data[i].filter(r => !r.IsReleased).length : data[i].length))))];
  },

  async people() {
    const rows = await api('/people');
    return [h('h1', {}, t('people')), h('div', { class: 'bar' }, btn(t('add'), () => personForm())),
      h('div', { class: 'card' }, table(rows, r => [
        btn(t('edit'), () => personForm(r.PersonID)), ' ',
        btn(t('remove'), async () => { if (confirmed()) await act('/people/' + r.PersonID, 'DELETE', null, route); }, 'danger')]))];
  },

  async applications() {
    const [rows, classes] = await Promise.all([api('/local-applications'), api('/license-classes')]);
    return [h('h1', {}, t('applications')),
      h('div', { class: 'card' }, h('h2', {}, t('newApplication')), form([
        field('personId', { type: 'number', min: 1, required: true }),
        field('licenseClassId', { label: 'licenseClass' }, classes.map(c => [c.LicenseClassID, c.ClassName]))
      ], async v => {
        const a = await api('/local-applications', 'POST', { personId: Number(v.personId), licenseClassId: Number(v.licenseClassId) });
        toast(t('done')); location.hash = 'application/' + a.localDrivingLicenseApplicationID;
      })),
      h('div', { class: 'card' }, table(rows, r =>
        h('a', { href: '#application/' + r.LocalDrivingLicenseApplicationID }, t('open'))))];
  },

  async application(id) {
    const base = '/local-applications/' + Number(id);
    const [a, ...tests] = await Promise.all([api(base), ...[1, 2, 3].map(n => api(`${base}/tests/${n}/appointments`))]);
    const open = a.statusText === 'New';
    const today = new Date().toLocaleDateString('en-CA');

    const sections = tests.map((rows, i) => {
      // A test is offered once the one before it is passed and it is not passed itself.
      const next = open && a.passedTests === i && !rows.some(r => !r.IsLocked);
      return h('div', { class: 'card' }, h('h2', {}, t('test' + (i + 1))),
        table(rows, r => open && !r.IsLocked && [true, false].map(passed =>
          btn(t(passed ? 'pass' : 'fail'), async () => {
            if (confirmed()) await act(`/appointments/${r.TestAppointmentID}/result`, 'POST', { passed, notes: '' }, route);
          }, passed ? '' : 'danger'))),
        next && form([field('date', { type: 'date', required: true, min: today, value: today })],
          v => act(`${base}/tests/${i + 1}/appointments`, 'POST', { date: v.date }, route)));
    });

    return [h('h1', {}, `${t('application')} #${a.localDrivingLicenseApplicationID}`),
      h('div', { class: 'card' }, h('dl', {},
        [['personId', a.applicantPersonID], ['status', a.statusText], ['passedTests', `${a.passedTests} / 3`], ['date', show(a.applicationDate)]]
          .map(([k, v]) => [h('dt', {}, t(k)), h('dd', {}, h('bdi', { dir: 'ltr' }, String(v)))])),
        open && h('p', { class: 'bar' },
          a.passedTests === 3 && btn(t('issue'), async () => {
            const r = await api(base + '/license', 'POST', { notes: '' });
            toast(t('done')); location.hash = 'licenses/' + r.licenseId;
          }),
          btn(t('cancelApplication'), async () => { if (confirmed()) await act(base + '/cancel', 'POST', null, route); }, 'danger'))),
      sections];
  },

  async licenses(id) {
    const find = h('form', {
      class: 'bar',
      onsubmit: e => { e.preventDefault(); location.hash = 'licenses/' + new FormData(e.target).get('id'); }
    }, h('input', { name: 'id', type: 'number', min: 1, required: true, placeholder: t('licenseId'), value: id }),
      h('button', {}, t('search')));
    if (!id) return [h('h1', {}, t('licenses')), find];

    const base = '/licenses/' + Number(id);
    const l = await api(base);
    const post = (label, path, body, cls) => btn(t(label), async () => {
      if (!confirmed()) return;
      const r = await api(base + path, 'POST', body);
      toast(t('done'));
      // Renewal and replacement create a new license, so move to it.
      if (r?.licenseID) location.hash = 'licenses/' + r.licenseID; else route();
    }, cls);

    return [h('h1', {}, t('licenses')), find,
      h('div', { class: 'card' }, h('dl', {}, Object.entries(l).map(([k, v]) => [h('dt', {}, column(k)), h('dd', {}, show(v))])),
        h('p', { class: 'bar' },
          post('renew', '/renew', { notes: l.notes || '' }),
          post('lost', '/replace', { reason: 'lost' }),
          post('damaged', '/replace', { reason: 'damaged' }),
          post('issueInternational', '/international'),
          l.isDetained && post('release', '/release')),
        !l.isDetained && form([field('fine', { type: 'number', min: 0, step: '0.01', required: true })],
          v => act(base + '/detain', 'POST', { fineFees: Number(v.fine) }, route)))];
  },

  async drivers(id) {
    if (id) {
      const [local, intl] = await Promise.all([api(`/drivers/${Number(id)}/licenses`), api(`/drivers/${Number(id)}/international-licenses`)]);
      return [h('h1', {}, `${t('drivers')} #${Number(id)}`),
        h('div', { class: 'card' }, h('h2', {}, t('licenses')),
          table(local, r => h('a', { href: '#licenses/' + r.LicenseID }, t('open')))),
        h('div', { class: 'card' }, h('h2', {}, t('international')), table(intl))];
    }
    const rows = await api('/drivers');
    return [h('h1', {}, t('drivers')), h('div', { class: 'card' },
      table(rows, r => h('a', { href: '#drivers/' + r.DriverID }, t('open'))))];
  },

  async international() {
    return [h('h1', {}, t('international')), h('div', { class: 'card' }, table(await api('/international-licenses')))];
  },

  async detained() {
    return [h('h1', {}, t('detained')), h('div', { class: 'card' },
      table(await api('/detained-licenses'), r => h('a', { href: '#licenses/' + r.LicenseID }, t('open'))))];
  },

  async users() {
    const rows = await api('/users');
    return [h('h1', {}, t('users')),
      h('div', { class: 'card' }, table(rows, r => r.UserID !== me.userID &&
        btn(t(r.IsActive ? 'deactivate' : 'activate'),
          () => act(`/users/${r.UserID}/active`, 'PUT', { isActive: !r.IsActive }, route)))),
      h('div', { class: 'card' }, h('h2', {}, t('add')), form([
        field('personId', { type: 'number', min: 1, required: true }),
        field('userName', { required: true, maxlength: 20 }),
        field('password', { type: 'password', required: true, maxlength: 20, autocomplete: 'new-password' })
      ], v => act('/users', 'POST', { ...v, personId: Number(v.personId) }, route))),
      h('div', { class: 'card' }, h('h2', {}, t('changePassword')), form([
        field('currentPassword', { type: 'password', required: true }),
        field('newPassword', { type: 'password', required: true, maxlength: 20, autocomplete: 'new-password' })
      ], v => act('/users/me/password', 'PUT', v, route)))];
  }
};

function frame() {
  document.documentElement.lang = lang;
  document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
  const current = location.hash.slice(1).split('/')[0] || 'home';
  $('nav').replaceChildren(...['home', 'people', 'applications', 'licenses', 'drivers', 'international', 'detained', 'users']
    .map(p => h('a', { href: '#' + p, class: p === current ? 'on' : '' }, t(p))));
  $('who').textContent = me?.userName || '';
  $('lang').textContent = lang === 'ar' ? 'English' : 'عربي';
  $('logout').textContent = t('logout');
}

function showLogin() {
  closePopup();
  $('top').hidden = true;
  $('view').replaceChildren(h('div', { class: 'card login' }, h('h1', {}, 'DVLD'),
    h('form', {
      onsubmit: e => {
        e.preventDefault();
        run(e.submitter, async () => {
          me = await api('/auth/login', 'POST', Object.fromEntries(new FormData(e.target)));
          me = await api('/auth/me');
          route();
        });
      }
    }, field('userName', { required: true, autocomplete: 'username' }),
      field('password', { type: 'password', required: true, autocomplete: 'current-password' }),
      h('button', {}, t('login')))));
}

let visit = 0;
async function route() {
  if (!me) return;
  const mine = ++visit;
  const [name, id] = location.hash.slice(1).split('/');
  $('top').hidden = false;
  closePopup();
  frame();
  try {
    const content = await (Object.hasOwn(pages, name) ? pages[name] : pages.home)(id);
    // Ignore a slow page if the user has moved on meanwhile.
    if (mine === visit && me) $('view').replaceChildren(...content.flat());
  } catch (e) {
    if (mine === visit && me) { $('view').replaceChildren(); toast(e.message, true); }
  }
}

$('lang').addEventListener('click', () => {
  lang = lang === 'ar' ? 'en' : 'ar';
  try { localStorage.setItem('lang', lang); } catch { /* ignore */ }
  route();
});
$('logout').addEventListener('click', e => run(e.target, async () => {
  await api('/auth/logout', 'POST');
  me = null; location.hash = ''; showLogin();
}));
window.addEventListener('hashchange', route);

(async () => {
  try { me = await api('/auth/me'); route(); }
  catch { showLogin(); }
})();
