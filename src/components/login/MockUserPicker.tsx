import { useAuth } from '../../auth/authContext'
import { getDefaultMockUserKey } from '../../mocks/mockUserSelection'
import { MOCK_USER_KEYS, MOCK_USERS } from '../../mocks/mockUsers'

export interface MockUserPickerProps {
  returnTo: string
  onCancel: () => void
}

export default function MockUserPicker({ returnTo, onCancel }: MockUserPickerProps) {
  const { signIn } = useAuth()
  const defaultKey = getDefaultMockUserKey()

  return (
    <div className="mt-4 rounded-lg border border-dashed border-amber-500 bg-amber-50 p-3 text-amber-900">
      <div className="flex items-center justify-between gap-2">
        <p className="text-[11px] font-semibold tracking-wide uppercase">Dev mock sign-in</p>
        <button
          type="button"
          onClick={onCancel}
          className="cursor-pointer border-0 bg-transparent p-0 text-[11px] font-semibold text-amber-800 underline"
        >
          Cancel
        </button>
      </div>
      <ul className="mt-2 grid list-none grid-cols-1 gap-1.5 pl-0 sm:grid-cols-2">
        {MOCK_USER_KEYS.map((key) => (
          <li key={key}>
            <button
              type="button"
              autoFocus={key === defaultKey}
              onClick={() => signIn({ returnTo, mockUserKey: key })}
              className={[
                'flex w-full cursor-pointer flex-col items-start rounded-md border bg-white px-2.5 py-1.5 text-left',
                'hover:border-amber-500 focus-visible:outline-2 focus-visible:outline-offset-1 focus-visible:outline-amber-600',
                key === defaultKey ? 'border-amber-500' : 'border-amber-200',
              ].join(' ')}
            >
              <span className="text-[12px] font-semibold text-slate-900">{MOCK_USERS[key].name}</span>
              <span className="text-[10.5px] text-slate-500">
                {key} · {MOCK_USERS[key].serviceNumber}
              </span>
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}
