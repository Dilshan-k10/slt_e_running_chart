import { useId } from 'react'
import { useNavigate } from 'react-router'
import { useAuth } from '../../auth/authContext'
import { ROUTES } from '../../constants/routes'
import { isMockUserKey, MOCK_USER_KEYS, MOCK_USERS } from '../../mocks/mockUsers'

export default function MockUserSwitcher() {
  const selectId = useId()
  const navigate = useNavigate()
  const { accountId, signIn } = useAuth()

  if (!isMockUserKey(accountId)) return null

  const handleChange = (value: string) => {
    if (!isMockUserKey(value)) return
    signIn({ returnTo: ROUTES.dashboard, mockUserKey: value })
    navigate(ROUTES.dashboard)
  }

  return (
    <div className="fixed right-3 bottom-3 z-50 flex items-center gap-2 rounded-lg border border-dashed border-amber-500 bg-amber-50 px-3 py-2 font-inter text-xs text-amber-900 shadow-lg">
      <label htmlFor={selectId} className="font-semibold">
        Mock user
      </label>
      <select
        id={selectId}
        value={accountId}
        onChange={(event) => handleChange(event.target.value)}
        className="rounded border border-amber-400 bg-white px-1.5 py-1 text-xs text-slate-900"
      >
        {MOCK_USER_KEYS.map((key) => (
          <option key={key} value={key}>
            {key} ({MOCK_USERS[key].serviceNumber})
          </option>
        ))}
      </select>
    </div>
  )
}
