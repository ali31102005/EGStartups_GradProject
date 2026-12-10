// src/mocks/products.ts
import type { Creator, Product, ProductDetails } from "../types";

const photo = (seed: string, size = 600) => `https://picsum.photos/seed/${seed}/${size}/${size}`;

const bobana: Creator = {
  id: "c1",
  name: "bobana",
  avatar: photo("bobana-avatar", 64),
  city: "القاهرة",
};

// A plain Product: what the card needs
export const mockProduct: Product = {
  id: "1",
  name: "Sun block",
  image: photo("sunblock"),
  price: 150,
  creator: bobana,
};

// A few more for the "more from creator" grid
export const mockProducts: Product[] = [
  mockProduct,
  { ...mockProduct, id: "2", name: "Lip balm", image: photo("lipbalm"), price: 90 },
  { ...mockProduct, id: "3", name: "Hand cream", image: photo("handcream"), price: 120 },
  { ...mockProduct, id: "4", name: "Body scrub", image: photo("bodyscrub"), price: 200 },
];

// ProductDetails: everything in Product, plus the page-only fields
export const mockProductDetails: ProductDetails = {
  id: "10",
  name: "مرطب بشرة",
  image: photo("moisturizer-1"),
  images: [
    photo("moisturizer-1"),
    photo("moisturizer-2"),
    photo("moisturizer-3"),
    photo("moisturizer-4"),
  ],
  price: 250,
  sizes: ["50 ml", "100 ml", "200 ml"],
  features: [
    "ترطيب عميق للوجه والكفين",
    "يحتوي على حمض الهيالورونيك",
    "عبوة ضغط",
    "للبشرة الجافة والمختلطة",
  ],
  buyerSatisfaction: 99,
  creator: bobana,
};