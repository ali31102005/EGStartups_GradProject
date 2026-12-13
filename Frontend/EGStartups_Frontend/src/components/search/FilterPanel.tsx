import { useState } from "react";
import "./FilterPanel.css";
import Button from "../ui/Button";
import ButtonSecondary from "../ui/ButtonSecondary";

export type FilterValues = {
  governorate: string;
  minPrice: number;
  maxPrice: number;
  brands: string[];
  categories: string[];
};

type FilterPanelProps = {
  isOpen: boolean;
  onClose: () => void;
  onApply?: (filters: FilterValues) => void;
};

const BRANDS = ["dear", "dracos", "bobana", "cerave"];
const CATEGORIES = ["واقي شمس", "غسول وجه"];

const MIN_PRICE = 0;
const MAX_PRICE = 5000;

const initialFilters: FilterValues = {
  governorate: "bobana",
  minPrice: 2500,
  maxPrice: 3500,
  brands: [],
  categories: [],
};

export default function FilterPanel({
  isOpen,
  onClose,
  onApply,
}: FilterPanelProps) {
  const [governorate, setGovernorate] = useState(initialFilters.governorate);
  const [minPrice, setMinPrice] = useState(initialFilters.minPrice);
  const [maxPrice, setMaxPrice] = useState(initialFilters.maxPrice);
  const [brands, setBrands] = useState<string[]>([]);
  const [categories, setCategories] = useState<string[]>([]);

  if (!isOpen) return null;

  const toggleSelection = (
    value: string,
    selected: string[],
    setSelected: (values: string[]) => void,
  ) => {
    setSelected(
      selected.includes(value)
        ? selected.filter((item) => item !== value)
        : [...selected, value],
    );
  };

  const clearFilters = () => {
    setGovernorate("");
    setMinPrice(MIN_PRICE);
    setMaxPrice(MAX_PRICE);
    setBrands([]);
    setCategories([]);
  };

  const applyFilters = () => {
    onApply?.({
      governorate,
      minPrice,
      maxPrice,
      brands,
      categories,
    });

    onClose();
  };

  const minPercent = ((minPrice - MIN_PRICE) / (MAX_PRICE - MIN_PRICE)) * 100;

  const maxPercent = ((maxPrice - MIN_PRICE) / (MAX_PRICE - MIN_PRICE)) * 100;

  return (
    <div
      dir="rtl"
      className="fixed left-0 top-[61px] z-50
        flex h-[min(754px,calc(100dvh-40px))] 
        w-[606px] max-w-[calc(100vw-2rem)]
        flex-col justify-between bg-[#FAF7F2]
        py-[41px] px-[16px]
        shadow-xl fixed inset-y-[61px] right-4 flex-col"
    >
      {/* Top section */}
      <div className="flex min-h-0 flex-1 flex-col">
        {/* Header */}
        <div className="relative flex h-[76px] items-center justify-center border-b border-[#E7E0D5] shrink-0">
          <h2 className="font-ruqaa text-[28px] font-bold text-[#171717]">
            فلتر المنتجات
          </h2>

          {/* Back arrow - closes the panel */}
          <button
            type="button"
            onClick={onClose}
            aria-label="إغلاق الفلتر"
            className="absolute left-5 flex h-9 w-9
              items-center justify-center text-[#292929]
              transition hover:opacity-60"
          >
            <svg
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="3"
              strokeLinecap="round"
              strokeLinejoin="round"
              className="h-6 w-6"
            >
              <path d="m15 18-6-6 6-6" />
            </svg>
          </button>
        </div>

        {/* Scrollable content */}
        <div className="min-h-0 flex-1 overflow-y-auto h-[423px]">
          {/* Governorate */}
          <section className="flex h-[75px] w-75 items-center justify-between gap-4 border rounded-md my-3 border-[#E7E0D5] px-5">
            <h3 className="font-ruqaa text-[23px] font-bold text-[#171717]">
              المحافظة
            </h3>

            <div className="relative">
              <select
                value={governorate}
                onChange={(e) => setGovernorate(e.target.value)}
                className="h-10 min-w-[115px] appearance-none
                rounded-md border border-[#E0E7DF]
                bg-[#E7F2EA] px-3 pl-9
                font-cairo text-[15px] text-black outline-none"
              >
                <option value="">اختار المحافظة</option>
                <option value="Cairo">Cairo</option>
              </select>

              <svg
                className="pointer-events-none absolute left-2 top-1/2
                h-5 w-5 -translate-y-1/2"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                strokeWidth="2.5"
              >
                <path d="m6 9 6 6 6-6" />
              </svg>
            </div>
          </section>

          {/* Price range */}
          <section className="flex h-[100px] flex-col justify-center gap-1 border-b border-[#E7E0D5] bg-[#F2EDE4] px-5 mb-3 rounded-md">
            <h3 className="font-ruqaa text-[23px] font-bold text-[#171717]">
              السعر
            </h3>

            <div className="filter-range-container">
              <div className="filter-range-track">
                <div
                  className="filter-range-selected"
                  style={{
                    left: `${minPercent}%`,
                    width: `${maxPercent - minPercent}%`,
                  }}
                />
              </div>

              {/* Minimum price - left circle */}
              <input
                type="range"
                min={MIN_PRICE}
                max={MAX_PRICE}
                value={minPrice}
                onChange={(e) =>
                  setMinPrice(Math.min(Number(e.target.value), maxPrice))
                }
                className="filter-range-input"
                aria-label="أقل سعر"
              />

              {/* Maximum price - right circle */}
              <input
                type="range"
                min={MIN_PRICE}
                max={MAX_PRICE}
                value={maxPrice}
                onChange={(e) =>
                  setMaxPrice(Math.max(Number(e.target.value), minPrice))
                }
                className="filter-range-input"
                aria-label="أعلى سعر"
              />
            </div>

            {/* Price labels */}
            <div
              dir="ltr"
              className="flex justify-between font-cairo text-[15px] text-black"
            >
              <span>{minPrice} جنيه</span>
              <span>{maxPrice} جنيه</span>
            </div>
          </section>

          {/* Brands */}
          <section className="flex min-h-[114px] flex-col justify-center gap-3 border-b border-[#E7E0D5] bg-[#F2EDE4] px-5 py-3 mb-3 rounded-md">
            <h3 className="font-ruqaa text-[23px] font-bold text-[#171717]">
              الماركات
            </h3>

            <div className="flex flex-wrap items-center justify-start gap-3">
              {BRANDS.map((brand) => {
                const isSelected = brands.includes(brand);

                return (
                  <button
                    key={brand}
                    type="button"
                    onClick={() => toggleSelection(brand, brands, setBrands)}
                    aria-pressed={isSelected}
                    className={`flex h-[36px] items-center gap-2
                    rounded-md border px-2 font-cairo text-[15px]
                    transition ${
                      isSelected
                        ? "border-[#247D70] bg-[#D8EDE4]"
                        : "border-[#E0E7DF] bg-[#E7F2EA]"
                    }`}
                  >
                    {brand}
                    <span
                      className={`flex h-[15px] w-[15px] shrink-0
                        items-center justify-center rounded-[3px] border ${
                          isSelected
                            ? "border-[#247D70] bg-[#247D70]"
                            : "border-[#17665E] bg-transparent"
                        }`}
                    >
                      {isSelected && (
                        <svg
                          viewBox="0 0 16 16"
                          className="h-3 w-3 text-white"
                          fill="none"
                          stroke="currentColor"
                          strokeWidth="2.5"
                          strokeLinecap="round"
                          strokeLinejoin="round"
                        >
                          <path d="m3 8 3 3 7-7" />
                        </svg>
                      )}
                    </span>
                  </button>
                );
              })}
            </div>
          </section>

          {/* Categories */}
          <section className="flex flex-col min-h-[75px] justify-between gap-3 bg-[#F2EDE4] px-5 py-3 rounded-md">
            <h3 className=" font-ruqaa text-[23px] font-bold text-[#171717]">
              الفئة
            </h3>

            <div className="flex flex-wrap items-center gap-3">
              {CATEGORIES.map((category) => {
                const isSelected = categories.includes(category);

                return (
                  <button
                    key={category}
                    type="button"
                    onClick={() =>
                      toggleSelection(category, categories, setCategories)
                    }
                    aria-pressed={isSelected}
                    className={`flex h-[36px] items-center gap-2
                    rounded-md border px-2 font-cairo text-[14px]
                    transition ${
                      isSelected
                        ? "border-[#247D70] bg-[#D8EDE4]"
                        : "border-[#E0E7DF] bg-[#E7F2EA]"
                    }`}
                  >
                    {category}
                    <span
                      className={`flex h-[15px] w-[15px] shrink-0
                        items-center justify-center rounded-[3px] border ${
                          isSelected
                            ? "border-[#247D70] bg-[#247D70]"
                            : "border-[#17665E] bg-transparent"
                        }`}
                    >
                      {isSelected && (
                        <svg
                          viewBox="0 0 16 16"
                          className="h-3 w-3 text-white"
                          fill="none"
                          stroke="currentColor"
                          strokeWidth="2.5"
                          strokeLinecap="round"
                          strokeLinejoin="round"
                        >
                          <path d="m3 8 3 3 7-7" />
                        </svg>
                      )}
                    </span>
                  </button>
                );
              })}
            </div>
          </section>
        </div>
      </div>
      {/* Bottom buttons */}
      <div className="flex w-full items-center justify-center gap-[100px] shrink-0 mt-4">
        <ButtonSecondary
          type="button"
          onClick={clearFilters}
          className="!h-[44px] !w-[231px] !min-w-0
            !rounded-[10px] !px-[10px] !py-[10px]
            !font-ruqaa !text-[16px] !font-normal !leading-6"
        >
          مسح الفلتر
        </ButtonSecondary>

        <div>
          <Button
            type="button"
            onClick={applyFilters}
            className="!h-[44px] !w-[231px] !min-w-0
            !rounded-[10px] !px-[10px] !py-[10px]
            !font-ruqaa !text-[16px] !font-normal !leading-6"
          >
            تطبيق الفلتر
          </Button>
        </div>
      </div>
    </div>
  );
}
