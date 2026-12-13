import sltMark from '../../assets/slt-logo-sidebar-mark.svg'

export interface SltLogoProps {
  className?: string
}

export default function SltLogo({ className = '' }: SltLogoProps) {
  return <img src={sltMark} alt="SLT-MOBITEL" width={45} height={27} className={`w-auto shrink-0 ${className}`} />
}
