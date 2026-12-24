import { useCallback, useState } from 'react'
import { useDebounce } from '../hooks/useDebounce.js'
import { useLoad } from '../hooks/useLoad.js'
import Alert from './Alert.jsx'
import Pagination from './Pagination.jsx'
import Spinner from './Spinner.jsx'
import Table from './Table.jsx'

const PAGE_SIZE = 10

/** A paged admin list. `load(params, signal)` must be stable; `columns(reload)` returns the column definitions. */
export default function SearchableTable({ load, columns, placeholder, version = 0 }) {
  const [text, setText] = useState('')
  const [page, setPage] = useState(1)
  const search = useDebounce(text.trim())
  const { data, error, reload } = useLoad(
    useCallback(
      (signal) => load({ search: search || undefined, page, pageSize: PAGE_SIZE }, signal),
      // eslint-disable-next-line react-hooks/exhaustive-deps -- a new version asks for a reload
      [load, search, page, version],
    ),
  )
  return (
    <>
      <input
        type="search"
        className="input mb-4 max-w-sm"
        placeholder={placeholder}
        aria-label={placeholder}
        maxLength={100}
        value={text}
        onChange={(event) => {
          setText(event.target.value)
          setPage(1)
        }}
      />
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && (
        <Table
          columns={columns(reload)}
          items={data.items}
          footer={
            <>
              <span>{data.totalCount.toLocaleString()} total</span>
              <Pagination page={data.page} totalPages={data.totalPages} onChange={setPage} />
            </>
          }
        />
      )}
    </>
  )
}
