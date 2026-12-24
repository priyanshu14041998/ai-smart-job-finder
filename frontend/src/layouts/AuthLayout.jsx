import { Outlet } from 'react-router-dom'
import Logo from '../components/Logo.jsx'

export default function AuthLayout() {
  return (
    <div className="grid min-h-dvh lg:grid-cols-2">
      <main className="flex flex-col px-6 py-8 sm:px-12">
        <Logo />
        <div className="mx-auto flex w-full max-w-sm flex-1 flex-col justify-center py-10">
          <Outlet />
        </div>
      </main>
      <aside className="hidden flex-col justify-center bg-brand-dark px-16 text-white lg:flex">
        <p className="max-w-md text-4xl leading-tight font-bold tracking-tight">
          One resume in. The right jobs, and a CV for each, out.
        </p>
        <p className="mt-5 max-w-md leading-relaxed text-teal-100">
          See what your resume really says, find openings that fit your skills, and tailor your CV without
          making anything up.
        </p>
      </aside>
    </div>
  )
}
