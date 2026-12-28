import { useState } from 'react'
import Button from '../../../../components/ui/Button'
import Dialog from '../../../../components/ui/Dialog'
import MenuButton from '../../../../components/ui/MenuButton'
import PrintPortal from '../../../../components/ui/PrintPortal'
import { useToast } from '../../../../components/ui/useToast'
import type { FuelPump } from '../../../../types/fuelPump'
import { buildFuelSlipData } from '../../../../utils/fuelSlip/fuelSlipData'
import {
  FUEL_SLIP_FORMATS,
  FuelSlipExportUnavailableError,
  printFuelSlip,
  type FuelSlipFormatOption,
} from '../../../../utils/fuelSlip/fuelSlipExports'
import { errorMessage } from '../../../../utils/messages'
import FuelSlip from './FuelSlip'

export interface FuelSlipDialogProps {
  pump: FuelPump
  onClose: () => void
}

export default function FuelSlipDialog({ pump, onClose }: FuelSlipDialogProps) {
  const [data] = useState(() => buildFuelSlipData(pump))
  const toast = useToast()

  const download = async (format: FuelSlipFormatOption) => {
    try {
      await format.download(data)
      toast.success(`${format.label} downloaded.`)
    } catch (reason) {
      if (reason instanceof FuelSlipExportUnavailableError) toast.info(reason.message)
      else toast.error(`The ${format.label} download failed: ${errorMessage(reason)}`)
    }
  }

  return (
    <Dialog open onClose={onClose} title="Fuel Filling Slip" variant="banner" size="lg">
      <div className="flex flex-col gap-4">
        <div className="flex flex-wrap items-center gap-3">
          <Button variant="navy" size="compact" onClick={printFuelSlip}>
            Print
          </Button>
          <MenuButton
            label="Download"
            items={FUEL_SLIP_FORMATS.map((format) => ({
              key: format.key,
              label: format.label,
              onSelect: () => void download(format),
            }))}
          />
        </div>
        <div className="overflow-auto">
          <FuelSlip data={data} className="min-w-[520px]" />
        </div>
      </div>
      <PrintPortal>
        <FuelSlip data={data} />
      </PrintPortal>
    </Dialog>
  )
}
