export const ROLES = { admin: 'Admin', user: 'User' }

export const homePathFor = (user) => (user.roles.includes(ROLES.admin) ? '/admin' : '/dashboard')
