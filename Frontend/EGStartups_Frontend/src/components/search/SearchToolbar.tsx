import Button from "../ui/Button";
import { useState } from "react";
import FilterPanel, { type FilterValues }  from "./FilterPanel";

/*start drop down arrow*/

type ToolbarSelectProps = {
  value: string;
  onChange: (value: string) => void;
  children: React.ReactNode;
};

function ToolbarSelect({ value, onChange, children }: ToolbarSelectProps) {
  return (
    <div className="relative shrink-0">
      <select
        dir="rtl"
        value={value}
        onChange={(e) => onChange(e.target.value)}
        className="appearance-none cursor-pointer bg-transparent pr-10 pl-2 py-2
          text-base font-cairo text-text-primary outline-none"
      >
        {children}
      </select>

      {/* Custom dropdown arrow */}
      <svg
        className="pointer-events-none absolute right-1 top-1/2 size-7
          -translate-y-1/2 text-text-primary"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        strokeWidth="2.3"
        strokeLinecap="round"
        strokeLinejoin="round"
      >
        <path d="m6 9 6 6 6-6" />
      </svg>
    </div>
  );
}

/*end drop down arrow*/

/*start search tool bar arrow*/

type SearchToolbarProps = {
  proximity: string;
  productSort: string;
  priceSort: string;
  category: string;

  onProximityChange: (value: string) => void;
  onProductSortChange: (value: string) => void;
  onPriceSortChange: (value: string) => void;
  onCategoryChange: (value: string) => void;
};

export default function SearchToolbar({
  proximity,
  productSort,
  priceSort,
  category,
  onProximityChange,
  onProductSortChange,
  onPriceSortChange,
  onCategoryChange,
}: SearchToolbarProps) {
  const selectStyle =
    "shrink-0 cursor-pointer bg-transparent text-base font-cairo text-text-primary outline-none";

  const [isFilterOpen, setIsFilterOpen] = useState(false);
  const handleApplyFilters = (filters: FilterValues) => {
  console.log("Applied filters:", filters);
  };
  return (
    <div
      dir="rtl"
      className="flex h-[85px] w-full items-center justify-between gap-[70px] bg-bg-surface px-[100px] py-[5px]"
    >
      {/* Sorting label */}
      <span className="shrink-0 whitespace-nowrap text-base font-cairo text-text-primary">
        الترتيب حسب
      </span>

      {/* Proximity */}
      <ToolbarSelect value={proximity} onChange={onProximityChange}>
        <option value="nearest">الأقرب</option>
        <option value="farthest">الأبعد</option>
      </ToolbarSelect>

      {/* Product sorting */}

      <ToolbarSelect value={productSort} onChange={onProductSortChange}>
        <option value="newest">المنتجات الجديدة</option>
        <option value="oldest">المنتجات الأقدم</option>
      </ToolbarSelect>

      {/* Price sorting */}

      <ToolbarSelect value={priceSort} onChange={onPriceSortChange}>
        <option value="default">السعر</option>
        <option value="low-high">من الأقل للأعلى</option>
        <option value="high-low">من الأعلى للأقل</option>
      </ToolbarSelect>

      {/* Category */}

      <ToolbarSelect value={category} onChange={onCategoryChange}>
        <option value="all">الفئة</option>
        <option value="bags">حقائب</option>
        <option value="beauty">الجمال</option>
      </ToolbarSelect>

      {/* Products button */}
      <div className="w-[120px] shrink-0">
        <Button
          onClick={() => setIsFilterOpen(true)}
          className="!h-10 !w-full !px-2 !text-sm !font-ruqaa !font-semibold !bg-bg-sunken !text-text-primary"
        >
          فلتر المنتجات
        </Button>
      </div>
      <section className="">
        <FilterPanel
        isOpen={isFilterOpen}
        onClose={() => setIsFilterOpen(false)}
        />
      </section>

    </div>
  );
}

/*end search tool bar*/
