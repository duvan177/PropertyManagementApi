// Crear la base de datos y colecciones
db = db.getSiblingDB("PropertyManagementDB");

// Crear colección de propietarios
db.createCollection("Owners");

// Insertar propietarios de ejemplo según el nuevo esquema
db.Owners.insertMany([
  {
    _id: ObjectId("65a1b2c3d4e5f6789012345a"),
    idOwner: "OWN001",
    name: "John Smith",
    address: "123 Main St, New York, NY 10001",
    photo: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150",
    birthDay: new Date("1985-06-15"),
    email: "john.smith@email.com",
    phone: "+1-555-0123",
    createdAt: new Date(),
  },
  {
    _id: ObjectId("65a1b2c3d4e5f6789012345b"),
    idOwner: "OWN002",
    name: "Maria Garcia",
    address: "456 Oak Ave, Los Angeles, CA 90210",
    photo: "https://images.unsplash.com/photo-1494790108755-2616b612b789?w=150",
    birthDay: new Date("1978-12-03"),
    email: "maria.garcia@email.com",
    phone: "+1-555-0124",
    createdAt: new Date(),
  },
  {
    _id: ObjectId("65a1b2c3d4e5f6789012345c"),
    idOwner: "OWN003",
    name: "David Johnson",
    address: "789 Pine St, Chicago, IL 60601",
    photo: "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=150",
    birthDay: new Date("1982-09-22"),
    email: "david.johnson@email.com",
    phone: "+1-555-0125",
    createdAt: new Date(),
  },
]);

// Crear colección de propiedades
db.createCollection("Properties");

// Insertar propiedades con el nuevo esquema
db.Properties.insertMany([
  {
    idProperty: "PROP001",
    idOwner: "OWN001",
    name: "Luxury Downtown Apartment",
    address: "100 Broadway, New York, NY 10005",
    price: 750000,
    codeInternal: "NYC-001",
    year: 2020,
    enabled: true,
    coordinates: {
      latitude: 40.7074,
      longitude: -74.0113,
    },
    location: {
      type: "Point",
      coordinates: [-74.0113, 40.7074],
    },
    images: [
      {
        idPropertyImage: "IMG001",
        idProperty: "PROP001",
        file: "https://images.unsplash.com/photo-1545324418-cc1a3fa10c00?w=500",
        enabled: true,
        createdAt: new Date(),
      },
      {
        idPropertyImage: "IMG002",
        idProperty: "PROP001",
        file: "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=500",
        enabled: true,
        createdAt: new Date(),
      },
    ],
    traces: [
      {
        idPropertyTrace: "TRACE001",
        dateSale: new Date("2023-01-15"),
        name: "Purchase",
        value: 750000,
        tax: 37500,
        idProperty: "PROP001",
        createdAt: new Date(),
      },
    ],
    createdAt: new Date(),
    updatedAt: new Date(),
  },
  {
    idProperty: "PROP002",
    idOwner: "OWN001",
    name: "Modern Studio in Manhattan",
    address: "250 West 57th Street, New York, NY 10019",
    price: 425000,
    codeInternal: "NYC-002",
    year: 2019,
    enabled: true,
    coordinates: {
      latitude: 40.7614,
      longitude: -73.9776,
    },
    location: {
      type: "Point",
      coordinates: [-73.9776, 40.7614],
    },
    images: [
      {
        idPropertyImage: "IMG003",
        idProperty: "PROP002",
        file: "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=500",
        enabled: true,
        createdAt: new Date(),
      },
    ],
    traces: [
      {
        idPropertyTrace: "TRACE002",
        dateSale: new Date("2023-03-10"),
        name: "Purchase",
        value: 425000,
        tax: 21250,
        idProperty: "PROP002",
        createdAt: new Date(),
      },
    ],
    createdAt: new Date(),
    updatedAt: new Date(),
  },
  {
    idProperty: "PROP003",
    idOwner: "OWN002",
    name: "Beachfront Villa",
    address: "2500 The Strand, Manhattan Beach, CA 90266",
    price: 2100000,
    codeInternal: "LAX-001",
    year: 2021,
    enabled: true,
    coordinates: {
      latitude: 33.8847,
      longitude: -118.4109,
    },
    location: {
      type: "Point",
      coordinates: [-118.4109, 33.8847],
    },
    images: [
      {
        idPropertyImage: "IMG004",
        idProperty: "PROP003",
        file: "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=500",
        enabled: true,
        createdAt: new Date(),
      },
      {
        idPropertyImage: "IMG005",
        idProperty: "PROP003",
        file: "https://images.unsplash.com/photo-1613490493576-7fde63acd811?w=500",
        enabled: true,
        createdAt: new Date(),
      },
    ],
    traces: [
      {
        idPropertyTrace: "TRACE003",
        dateSale: new Date("2023-02-20"),
        name: "Purchase",
        value: 2100000,
        tax: 105000,
        idProperty: "PROP003",
        createdAt: new Date(),
      },
      {
        idPropertyTrace: "TRACE004",
        dateSale: new Date("2023-06-15"),
        name: "Improvement",
        value: 150000,
        tax: 7500,
        idProperty: "PROP003",
        createdAt: new Date(),
      },
    ],
    createdAt: new Date(),
    updatedAt: new Date(),
  },
  {
    idProperty: "PROP004",
    idOwner: "OWN002",
    name: "Hollywood Hills House",
    address: "1500 Blue Jay Way, Los Angeles, CA 90069",
    price: 1250000,
    codeInternal: "LAX-002",
    year: 2018,
    enabled: true,
    coordinates: {
      latitude: 34.1184,
      longitude: -118.357,
    },
    location: {
      type: "Point",
      coordinates: [-118.357, 34.1184],
    },
    images: [
      {
        idPropertyImage: "IMG006",
        idProperty: "PROP004",
        file: "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=500",
        enabled: true,
        createdAt: new Date(),
      },
    ],
    traces: [
      {
        idPropertyTrace: "TRACE005",
        dateSale: new Date("2023-04-05"),
        name: "Purchase",
        value: 1250000,
        tax: 62500,
        idProperty: "PROP004",
        createdAt: new Date(),
      },
    ],
    createdAt: new Date(),
    updatedAt: new Date(),
  },
  {
    idProperty: "PROP005",
    idOwner: "OWN003",
    name: "Chicago Loft",
    address: "500 N Lake Shore Dr, Chicago, IL 60611",
    price: 650000,
    codeInternal: "CHI-001",
    year: 2017,
    enabled: true,
    coordinates: {
      latitude: 41.8919,
      longitude: -87.6051,
    },
    location: {
      type: "Point",
      coordinates: [-87.6051, 41.8919],
    },
    images: [
      {
        idPropertyImage: "IMG007",
        idProperty: "PROP005",
        file: "https://images.unsplash.com/photo-1484154218962-a197022b5858?w=500",
        enabled: true,
        createdAt: new Date(),
      },
    ],
    traces: [
      {
        idPropertyTrace: "TRACE006",
        dateSale: new Date("2023-05-12"),
        name: "Purchase",
        value: 650000,
        tax: 32500,
        idProperty: "PROP005",
        createdAt: new Date(),
      },
    ],
    createdAt: new Date(),
    updatedAt: new Date(),
  },
  {
    idProperty: "PROP006",
    idOwner: "OWN003",
    name: "River North Condo",
    address: "200 N Columbus Dr, Chicago, IL 60601",
    price: 480000,
    codeInternal: "CHI-002",
    year: 2016,
    enabled: true,
    coordinates: {
      latitude: 41.8866,
      longitude: -87.62,
    },
    location: {
      type: "Point",
      coordinates: [-87.62, 41.8866],
    },
    images: [
      {
        idPropertyImage: "IMG008",
        idProperty: "PROP006",
        file: "https://images.unsplash.com/photo-1493809842364-78817add7ffb?w=500",
        enabled: true,
        createdAt: new Date(),
      },
    ],
    traces: [
      {
        idPropertyTrace: "TRACE007",
        dateSale: new Date("2023-07-20"),
        name: "Purchase",
        value: 480000,
        tax: 24000,
        idProperty: "PROP006",
        createdAt: new Date(),
      },
    ],
    createdAt: new Date(),
    updatedAt: new Date(),
  },
]);

// Crear índices para mejor rendimiento
db.Properties.createIndex({ name: "text", address: "text" });
db.Properties.createIndex({ price: 1 });
db.Properties.createIndex({ idOwner: 1 });
db.Properties.createIndex({ idProperty: 1 }, { unique: true });
db.Properties.createIndex({ codeInternal: 1 });
db.Properties.createIndex({ enabled: 1 });
db.Properties.createIndex({ year: 1 });
db.Properties.createIndex({ location: "2dsphere" });

db.Owners.createIndex({ email: 1 }, { unique: true });
db.Owners.createIndex({ idOwner: 1 }, { unique: true });

print("Database initialized with updated schema!");
print("Owners created: " + db.Owners.countDocuments());
print("Properties created: " + db.Properties.countDocuments());

// Verificar índices creados
print("Indexes on Properties collection:");
db.Properties.getIndexes().forEach((index) => print("- " + index.name));

print("Indexes on Owners collection:");
db.Owners.getIndexes().forEach((index) => print("- " + index.name));
