// src/pages/ProductPage.tsx
import { useState } from "react";
import NavBar from "../../components/NavBar";
import Button from "../../components/ui/Button";
import ButtonSecondary from "../../components/ui/ButtonSecondary";
import ProductCard from "../../components/ProductCard";
import type { Product, ProductDetails } from "../../types";
import HeartOutlined from "~icons/ant-design/heart-outlined";
import HeartFilled from "~icons/ant-design/heart-filled";
import PinIcon from "~icons/ant-design/environment-outlined";
import CheckIcon from "~icons/ant-design/check-circle-filled";
import PlusIcon from "~icons/ant-design/plus-outlined";
import CartIcon from "~icons/ant-design/shopping-cart-outlined";
import TruckIcon from "~icons/fa7-solid/shipping-fast";
import LeftIcon from "~icons/ant-design/left-outlined";
import RightIcon from "~icons/ant-design/right-outlined";
import QuantityStepper from "../../components/ui/QuantityStepper";

// All page text in one place, swap for i18n later
const copy = {
  currency: "جنيه",
  quantity: "الكمية",
  size: "الحجم",
  buy: "شراء",
  addToCart: "للسلة",
  delivery: "توصيل لجميع انحاء الجمهورية",
  ctaHeading: "عندك براند او بزنس وحابب تكبره؟!",
  ctaRegister: "سجل في الدكانة دلوقتي",
  ctaDiscover: "اكتشف مجتمع الدكانة",
  favorite: "Add to favorites",
  increase: "Increase quantity",
  decrease: "Decrease quantity",
  previous: "Previous image",
  next: "Next image",
  image: (n: number) => `Image ${n}`,
  ask: (name: string) => `اسأل ${name} ?`,
  satisfaction: (rate: number, name: string) => `${rate}% من المشتريين وقفوا في ${name}`,
  moreFrom: (name: string) => `منتجات اكثر من ${name}`,
};

const focusRing =
  "focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-focus-ring";

/* ---------- local pieces ---------- */

function ProductGallery({ images, alt }: { images: string[]; alt: string }) {
  const [index, setIndex] = useState(0);
  const go = (delta: number) => setIndex((i) => (i + delta + images.length) % images.length);
  const arrow = `absolute top-1/2 -translate-y-1/2 rounded p-1 text-text-primary ${focusRing}`;

  return (
    // dir="ltr": the carousel reads left-to-right even on an RTL page
    <div dir="ltr" className="flex w-full max-w-md flex-col gap-3">
      <div className="relative aspect-square overflow-hidden rounded-2xl bg-bg-surface">
        <img src={images[index]} alt={alt} className="size-full object-cover" />
        <button type="button" aria-label={copy.previous} onClick={() => go(-1)} className={`${arrow} left-2`}>
          <LeftIcon aria-hidden />
        </button>
        <button type="button" aria-label={copy.next} onClick={() => go(1)} className={`${arrow} right-2`}>
          <RightIcon aria-hidden />
        </button>
      </div>

      {/* position dots (decorative, the thumbnails are the real navigation) */}
      <div aria-hidden className="flex justify-center gap-1.5">
        {images.map((_, i) => (
          <span
            key={i}
            className={`size-1.5 rounded-full ${i === index ? "bg-text-primary" : "bg-border-strong"}`}
          />
        ))}
      </div>

      <div className="flex gap-3 justify-center overflow-x-auto p-1">
        {images.map((src, i) => (
          <button
            key={i}
            type="button"
            aria-label={copy.image(i + 1)}
            aria-current={i === index}
            onClick={() => setIndex(i)}
            className={`size-24 shrink-0 overflow-hidden rounded-lg border-2 ${focusRing}
              ${i === index ? "border-action-primary" : "border-transparent"}`}
          >
            <img src={src} alt="" className="size-full object-cover" />
          </button>
        ))}
      </div>
    </div>
  );
}



/* ---------- page ---------- */

type ProductPageProps = {
  product: ProductDetails;
  moreFromCreator: Product[];
};

export default function ProductPage({ product, moreFromCreator }: ProductPageProps) {
  const { name, price, creator, images, sizes, features, buyerSatisfaction } = product;
  const [isFavorite, setIsFavorite] = useState(false);
  const [quantity, setQuantity] = useState(1);
  const [size, setSize] = useState(sizes[0]);

  return (
    <div className="min-h-screen bg-bg-canvas text-text-primary">
      <NavBar />

      <main dir="rtl" className="mx-auto flex w-[80%] flex-col gap-16 py-8 font-cairo text-primary">
        <section className="grid items-start gap-10 lg:grid-cols-2">
        
          <div className="flex flex-col gap-5">
            <div className="flex items-start justify-between gap-4">
              <h1 className="font-display font-ruqaa text-4xl">{name}</h1>
              <div>
                <p className="text-2xl font-bold font-ruqaa">{creator.name}</p>
                {creator.city && (
                  <p className="flex items-center gap-1 text-sm text-text-muted">
                    <PinIcon aria-hidden />
                    {creator.city}
                  </p>
                )}
              </div>
            </div>

            <p className="flex items-baseline gap-2 text-action-primary">
              <span className="text-6xl font-medium tabular-nums">{price}</span>
              <span className="text-base">{copy.currency}</span>
            </p>

            <div className="flex items-center gap-4">
              <span>{copy.quantity}</span>
              <QuantityStepper value={quantity} onChange={setQuantity} />
            </div>

            <div className="flex flex-wrap items-center gap-3">
              <span id="size-label">{copy.size}</span>
              <div role="radiogroup" aria-labelledby="size-label" className="flex flex-wrap gap-2">
                {sizes.map((s) => (
                  <button
                    key={s}
                    type="button"
                    role="radio"
                    aria-checked={s === size}
                    onClick={() => setSize(s)}
                    dir="ltr"
                    className={`rounded-full px-4 py-1 text-sm ${focusRing}
                      ${s === size ? "bg-action-primary-tint text-action-on-tint" : "bg-bg-sunken"}`}
                  >
                    {s}
                  </button>
                ))}
              </div>
            </div>

            <ul className="flex flex-wrap gap-2">
              {features.map((f) => (
                <li key={f} className="rounded-full bg-bg-sunken px-4 py-1.5 text-sm">
                  {f}
                </li>
              ))}
            </ul>

            <p className="flex items-center gap-2 text-sm">
              <CheckIcon aria-hidden className="text-action-primary" />
              {copy.satisfaction(buyerSatisfaction, creator.name)}
            </p>

            <button
              type="button"
              className={`flex w-full items-center gap-3 rounded-xl bg-bg-sunken px-4 py-3 ${focusRing}`}
            >
              <PlusIcon aria-hidden className="text-2xl" />
              {copy.ask(creator.name)}
            </button>

            <div className="grid grid-cols-2 gap-4">
              <Button className="text-2xl text-text-inverse">
                {copy.addToCart}
                <CartIcon aria-hidden />
              </Button>
              <ButtonSecondary className="text-2xl">
                {copy.buy}
              </ButtonSecondary>
            </div>

            <p className="flex items-center gap-2 text-sm">
              <TruckIcon aria-hidden className="text-lg text-action-primary" />
              {copy.delivery}
            </p>
          </div>

          <div className="order-first flex gap-4 lg:order-0">
            <div className="">
              <ProductGallery images={images} alt={name} />
            </div>
            <button
              type="button"
              aria-label={copy.favorite}
              aria-pressed={isFavorite}
              onClick={() => setIsFavorite((prev) => !prev)}
              className={`shrink-0 self-start rounded text-3xl ${focusRing}
                ${isFavorite ? "text-error-default" : "text-text-primary"}`}
            >
              {isFavorite ? <HeartFilled /> : <HeartOutlined />}
            </button>
          </div>
        </section>

        <section aria-labelledby="more-heading" className="flex flex-col gap-4">
          <h2 id="more-heading" className="text-sm underline">
            {copy.moreFrom(creator.name)}
          </h2>
          <div className="grid grid-cols-[repeat(auto-fill,minmax(14rem,1fr))] gap-6">
            {moreFromCreator.map((p) => (
              <ProductCard key={p.id} product={p} />
            ))}
          </div>
        </section>

        <section className="flex flex-col items-center gap-8 py-12 text-center">
          <h2 className="font-display font-ruqaa text-5xl">{copy.ctaHeading}</h2>
          <div className="flex flex-wrap justify-center gap-4">
            <div className="w-64">
              <Button className="text-lg">{copy.ctaRegister}</Button>
            </div>
            <div className="w-64">
              <ButtonSecondary className="text-lg">
                {copy.ctaDiscover}
              </ButtonSecondary>
            </div>
          </div>
        </section>
      </main>
    </div>
  );
}