const dateFormat = new Intl.DateTimeFormat(undefined, { dateStyle: 'medium' })
const dateTimeFormat = new Intl.DateTimeFormat(undefined, { dateStyle: 'medium', timeStyle: 'short' })

export const formatDate = (iso) => dateFormat.format(new Date(iso))
export const formatDateTime = (iso) => (iso ? dateTimeFormat.format(new Date(iso)) : 'Never')

export const formatFileSize = (bytes) =>
  bytes < 1024 * 1024 ? `${Math.max(1, Math.round(bytes / 1024))} KB` : `${(bytes / 1024 / 1024).toFixed(1)} MB`

export const formatExperience = (min, max) =>
  min === null ? null : max ? `${min}–${max} years` : min === 0 ? 'Freshers welcome' : `${min}+ years`

export const formatSalary = (min, max, currency) =>
  min || max ? `${currency ?? ''} ${[min, max].filter(Boolean).map((n) => n.toLocaleString()).join(' – ')}`.trim() : null

export const WORK_MODES = { OnSite: 'On-site', Hybrid: 'Hybrid', Remote: 'Remote' }
export const APPLICATION_STATUSES = ['Applied', 'Interviewing', 'Offered', 'Rejected', 'Withdrawn']
