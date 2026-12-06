import IconButton from '../ui/IconButton'
import CloseIcon from '../ui/icons/CloseIcon'
import LoginBrandPanel from './LoginBrandPanel'
import LoginSignInPanel from './LoginSignInPanel'

export interface LoginCardProps {
  returnTo: string
  titleId: string
  onClose: () => void
}

export default function LoginCard({ returnTo, titleId, onClose }: LoginCardProps) {
  return (
    <div className="relative flex w-full flex-col overflow-hidden rounded-2xl bg-white text-left shadow-2xl md:h-[505px] md:w-[794px] md:flex-row">
      <LoginBrandPanel />
      <LoginSignInPanel returnTo={returnTo} titleId={titleId} />
      <IconButton
        label="Close sign-in"
        icon={<CloseIcon className="size-4" />}
        onClick={onClose}
        variant="secondary"
        className="absolute! top-3 right-3 size-8! rounded-lg! bg-slate-50! text-slate-500 md:top-4 md:right-4"
      />
    </div>
  )
}
