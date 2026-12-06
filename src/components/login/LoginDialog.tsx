import { useEffect, useId, useRef } from 'react'
import { useNavigate } from 'react-router'
import { useAuth } from '../../auth/authContext'
import { readReturnTo } from '../../auth/returnTo'
import { ROUTES } from '../../constants/routes'
import LoginCard from './LoginCard'

export interface LoginDialogProps {
  open: boolean
  onClose: () => void
}

export default function LoginDialog({ open, onClose }: LoginDialogProps) {
  const dialogRef = useRef<HTMLDialogElement>(null)
  const titleId = useId()
  const navigate = useNavigate()
  const { status } = useAuth()

  useEffect(() => {
    const dialog = dialogRef.current
    if (!dialog) return
    if (open && !dialog.open) dialog.showModal()
    if (!open && dialog.open) dialog.close()
  }, [open])

  useEffect(() => {
    if (open && status === 'signedIn') navigate(readReturnTo() ?? ROUTES.dashboard, { replace: true })
  }, [open, status, navigate])

  return (
    <dialog
      ref={dialogRef}
      aria-labelledby={titleId}
      onClose={onClose}
      className="m-auto max-h-[calc(100dvh-1.5rem)] w-[calc(100vw-1.5rem)] max-w-[794px] overflow-y-auto border-0 bg-transparent p-0 backdrop:bg-[#020c1b]/70 backdrop:backdrop-blur-sm md:overflow-visible"
    >
      {open && <LoginCard returnTo={ROUTES.dashboard} titleId={titleId} onClose={onClose} />}
    </dialog>
  )
}
