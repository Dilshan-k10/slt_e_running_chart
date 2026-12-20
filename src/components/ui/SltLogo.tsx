import sltMark from '../../assets/slt-logo-mark.png'

export interface SltLogoProps {
  className?: string
  boxed?: boolean
}

export default function SltLogo({ className = '', boxed = true }: SltLogoProps) {
  return (
    <img
      src={sltMark}
      alt="SLT-MOBITEL"
      width={boxed ? 45 : 420}
      height={boxed ? 27 : 159}
      className={`w-auto shrink-0 ${boxed ? 'aspect-[45/27] object-contain' : ''} ${className}`}
    />
  )
}
