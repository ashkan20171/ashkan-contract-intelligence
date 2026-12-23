/** Convert a Jalali calendar date to its Gregorian equivalent. */
export function jalaliToGregorian(jy, jm, jd) {
  jy += 1595;
  let days = -355668 + 365 * jy + Math.floor(jy / 33) * 8 + Math.floor(((jy % 33) + 3) / 4) + jd
    + (jm < 7 ? (jm - 1) * 31 : (jm - 7) * 30 + 186);
  let gy = 400 * Math.floor(days / 146097);
  days %= 146097;
  if (days > 36524) {
    gy += 100 * Math.floor(--days / 36524);
    days %= 36524;
    if (days >= 365) days++;
  }
  gy += 4 * Math.floor(days / 1461);
  days %= 1461;
  if (days > 365) {
    gy += Math.floor((days - 1) / 365);
    days = (days - 1) % 365;
  }
  let gd = days + 1;
  const leap = (gy % 4 === 0 && gy % 100 !== 0) || gy % 400 === 0;
  const monthDays = [0, 31, leap ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
  let gm = 1;
  while (gm <= 12 && gd > monthDays[gm]) {
    gd -= monthDays[gm];
    gm++;
  }
  return [gy, gm, gd];
}

export function normalizeDigits(value) {
  return String(value ?? '').replace(/[۰-۹]/g, digit => '۰۱۲۳۴۵۶۷۸۹'.indexOf(digit));
}

function parseAppDate(value) {
  if (!value) return null;
  const raw = normalizeDigits(value).trim();
  const parts = raw.match(/^(\d{4})[\/-](\d{1,2})[\/-](\d{1,2})/);
  if (!parts) return new Date(raw);
  let year = Number(parts[1]);
  let month = Number(parts[2]);
  let day = Number(parts[3]);
  if (year < 1700) [year, month, day] = jalaliToGregorian(year, month, day);
  return new Date(Date.UTC(year, month - 1, day, 12));
}

/** Persian mode renders Jalali dates; English mode renders Gregorian dates. */
export function formatDate(value, isPersian) {
  const date = parseAppDate(value);
  if (!date || Number.isNaN(date.getTime())) return value || '—';
  return new Intl.DateTimeFormat(isPersian ? 'fa-IR-u-ca-persian' : 'en-GB', {
    year: 'numeric', month: 'short', day: 'numeric', timeZone: 'UTC'
  }).format(date);
}

export function formatDateTime(value, isPersian) {
  const date = value ? new Date(value) : new Date();
  if (Number.isNaN(date.getTime())) return formatDate(value, isPersian);
  return new Intl.DateTimeFormat(isPersian ? 'fa-IR-u-ca-persian' : 'en-GB', {
    year: 'numeric', month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit'
  }).format(date);
}
