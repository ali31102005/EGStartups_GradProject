export type Creator = {
  id: string;
  name: string;
  avatar: string;
  city: string;
};

export type Product = {
  id: string;
  name: string;
  image: string;
  price: number;
  creator: Creator;
};

export type ProductDetails = Product & {
  images: string[];
  sizes: string[];
  features: string[];
  buyerSatisfaction: number; // percent
};