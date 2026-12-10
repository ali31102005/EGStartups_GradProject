import PlusIcon from "~icons/ant-design/plus-outlined";
import MinusIcon from "~icons/ant-design/minus-outlined";

const focusRing =
  "focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-focus-ring";

export default function QuantityStepper({
  value,
  onChange,
  min = 1,
  max = 99,
}: {
  value: number;
  onChange: (next: number) => void;
  min?: number;
  max?: number;
}) {
  const step = `grid size-7 place-items-center rounded-full text-xl disabled:text-text-disabled ${focusRing}`;
  return (
    
    <div dir="ltr" className="flex items-center gap-3">
      <button type="button" aria-label="Decrease Quantity" disabled={value <= min} onClick={() => onChange(value - 1)} className={step}>
        <MinusIcon aria-hidden />
      </button>
      <span aria-live="polite" className="grid h-8 min-w-10 place-items-center rounded-lg bg-bg-surface px-2 tabular-nums">
        {value}
      </span>
      <button type="button" aria-label="Increase Quantity" disabled={value >= max} onClick={() => onChange(value + 1)} className={step}>
        <PlusIcon aria-hidden />
      </button>
    </div>
  );
}