import { Link } from 'react-router-dom'

export default function NoResumeHint() {
  return (
    <div className="card flex flex-wrap items-center justify-between gap-4 p-5">
      <p className="text-sm">
        <span className="font-bold">Upload your resume to see how well each job fits you.</span>
        <span className="block text-muted">Jobs are sorted by date until then.</span>
      </p>
      <Link to="/resumes" className="btn btn-primary">
        Upload resume
      </Link>
    </div>
  )
}
