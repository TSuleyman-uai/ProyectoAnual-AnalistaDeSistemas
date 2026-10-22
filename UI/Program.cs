using BLL.Services;
using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Domain.Proveedor;

namespace UI_Consola
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            /*
            //foreach (PropertyDescriptor descriptor in TypeDescriptor.GetProperties(cliente))
            //{
            //    string name = descriptor.Name;
            //    object value = descriptor.GetValue(cliente);
            //    Console.WriteLine("{0}={1}", name, value);
            //}

            //Provincia provincia = ProvinciaService.Current.GetOne(Guid.Parse("FF439DB1-E945-4F2F-B626-92E97F5C199A"));
            ProbarLugares();

            Console.WriteLine($"");

            Localidad localidad = LocalidadService.Current.GetOne(Guid.Parse("E363BFC3-12D8-4714-B494-D5E31A6F18AF"));


            ProbarTodo(localidad);



            Console.ReadKey();
        }

        private static void ProbarLugares()
        {
            #region Provincia
            Provincia bsas = new Provincia
            {
                IdProvincia = Guid.NewGuid(),
                Nombre = "Buenos Aires"
            };

            Provincia cordoba = new Provincia
            {
                IdProvincia = Guid.NewGuid(),
                Nombre = "Córdoba"
            };

            ProvinciaService.Current.Add(bsas);
            ProvinciaService.Current.Add(cordoba);

            Console.WriteLine("--------PROVINCIAS--------\n");
            Console.WriteLine($"Provincia: {ProvinciaService.Current.GetOne(bsas.IdProvincia).Nombre}");
            Console.WriteLine($"Provincia: {ProvinciaService.Current.GetOne(cordoba.IdProvincia).Nombre} \n");
            Console.WriteLine("Las provincias existentes son:");
            foreach (var provincia in ProvinciaService.Current.GetAll())
            {
                Console.WriteLine($"{provincia.Nombre}");
            }

            bsas.Nombre = "Probando cambio de nombre";
            ProvinciaService.Current.Update(bsas);

            Console.WriteLine($"Provincia: {ProvinciaService.Current.GetOne(bsas.IdProvincia).Nombre}");

            bsas.Nombre = "Buenos Aires";
            ProvinciaService.Current.Update(bsas);



            ProvinciaService.Current.Disable(cordoba.IdProvincia);

            Console.WriteLine($"¿Provincia?: {ProvinciaService.Current.GetOne(cordoba.IdProvincia).Nombre}");
            #endregion

            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");

            #region Localidad
            Localidad blg = new Localidad();
            blg.IdLocalidad = Guid.NewGuid();
            blg.Nombre = "Boulogne";
            blg.Provincia = bsas;

            Localidad martinez = new Localidad();
            martinez.IdLocalidad = Guid.NewGuid();
            martinez.Nombre = "Martínez";
            martinez.Provincia = bsas;

            LocalidadService.Current.Add(blg);
            LocalidadService.Current.Add(martinez);

            Console.WriteLine("--------LOCALIDADES--------\n");
            Console.WriteLine($"Localidad: {LocalidadService.Current.GetOne(blg.IdLocalidad).Nombre}");
            Console.WriteLine($"Localidad: {LocalidadService.Current.GetOne(martinez.IdLocalidad).Nombre} \n");
            Console.WriteLine("Los localidades existentes son:");
            foreach (var localidad in LocalidadService.Current.GetAll())
            {
                Console.WriteLine($"{localidad.Nombre}");
            }
            Console.Write("\n");
            Console.WriteLine($"Las localidades existentes en {bsas.Nombre} son:");
            foreach (var localidad in LocalidadService.Current.GetListByIdProvincia(bsas.IdProvincia))
            {
                Console.WriteLine($"{localidad.Nombre}");
            }
            Console.Write("\n");
            blg.Nombre = "BLGGGGGGGGGGG";
            LocalidadService.Current.Update(blg);

            Console.WriteLine($"Localidad: {LocalidadService.Current.GetOne(blg.IdLocalidad).Nombre}");

            blg.Nombre = "Boulogne";
            LocalidadService.Current.Update(blg);

            Console.Write("\n");

            LocalidadService.Current.Disable(martinez.IdLocalidad);

            Console.WriteLine($"¿Localidad?: {LocalidadService.Current.GetOne(martinez.IdLocalidad).Nombre}");
            #endregion

            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
        }

        private static void ProbarTodo(Localidad localidad)
        {
            #region Sucursal
            Sucursal sucursal = new Sucursal()
            {
                IdSucursal = Guid.NewGuid(),
                Direccion = "Marpla 1002",
                Localidad = localidad
            };

            Sucursal sucursal2 = new Sucursal()
            {
                
                IdSucursal = Guid.NewGuid(),
                Direccion = "Jets 77",
                Localidad = localidad
            };

            SucursalService.Current.Add(sucursal);
            SucursalService.Current.Add(sucursal2);

            Console.WriteLine("--------SUCURSALES--------\n");
            Console.WriteLine($"Sucursal: {SucursalService.Current.GetOne(sucursal.IdSucursal).Direccion}");
            Console.WriteLine($"Sucursal: {SucursalService.Current.GetOne(sucursal2.IdSucursal).Direccion} \n");
            Console.WriteLine("Las sucursales existentes son:");
            foreach (var loc in SucursalService.Current.GetAll())
            {
                Console.WriteLine($"{loc.Direccion}");
            }

            Console.WriteLine($"Las sucursales existentes en {localidad.Nombre} son:");
            foreach (var loc in SucursalService.Current.GetListByIdLocalidad(localidad.IdLocalidad))
            {
                Console.WriteLine($"{loc.Direccion}");
            }

            sucursal.Direccion = "SANIIII";
            SucursalService.Current.Update(sucursal);

            Console.WriteLine($"Sucursal: {SucursalService.Current.GetOne(sucursal.IdSucursal).Direccion}");

            sucursal.Direccion = "Marpla 1002";
            SucursalService.Current.Update(sucursal);


            SucursalService.Current.Disable(sucursal2.IdSucursal);

            Console.WriteLine($"¿Sucursal?: {SucursalService.Current.GetOne(sucursal2.IdSucursal).Direccion}");
            #endregion // falta stock
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Cliente
            Cliente cliente = new Cliente
            {
                IdPersona = Guid.NewGuid(),
                Nombre = "José",
                Apellido = "Coroco",
                CUIL = 20336655445,
                Domicilio = "Irigoyen 633",
                Localidad = localidad,
                Email = "josecoroco@gmail.com",
                Telefono = 1147105566,
                IdCliente = Guid.NewGuid(),
                CondicionFiscal = Cliente.CondicionFiscal.ConsumidorFinal,
                RazonSocial = "COROJOSE"
            };

            Cliente cliente2 = new Cliente
            {
                IdPersona = Guid.NewGuid(),
                Nombre = "Manuel",
                Apellido = "Vinccenzo",
                CUIL = 20238620745,
                Domicilio = "Gardel 707",
                Localidad = localidad,
                Email = "manuvinccenzo@gmail.com",
                Telefono = 1147177786,
                IdCliente = Guid.NewGuid(),
                CondicionFiscal = Cliente.CondicionFiscal.Monotributista,
                RazonSocial = "MANUVIN"
            };

            ClienteService.Current.Add(cliente);
            ClienteService.Current.Add(cliente2);


            Console.WriteLine("--------CLIENTES--------\n");
            Console.WriteLine($"Clientes: {ClienteService.Current.GetOne(cliente.IdCliente).Nombre}");
            Console.WriteLine($"Clientes: {ClienteService.Current.GetOne(cliente2.IdCliente).Nombre} \n");

            Console.WriteLine("Los clientes existentes son:");
            foreach (var cli in ClienteService.Current.GetAll())
            {
                Console.WriteLine($"{cli.Nombre}");
            }

            Console.WriteLine($"\nLos clientes existentes en {localidad.Nombre} son:");
            foreach (var cli in ClienteService.Current.GetListByIdLocalidad(localidad.IdLocalidad))
            {
                Console.WriteLine($"{cli.Nombre}");
            }

            cliente.Nombre = "Probando cambio de nombre";
            ClienteService.Current.Update(cliente);

            Console.WriteLine($"Cliente: {ClienteService.Current.GetOne(cliente.IdCliente).Nombre}");

            cliente.Nombre = "José";
            ClienteService.Current.Update(cliente);


            ClienteService.Current.Disable(cliente2.IdCliente);

            Console.WriteLine($"¿Cliente?: {ClienteService.Current.GetOne(cliente2.IdCliente).Nombre}");
            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Empleado
            Empleado empleado = new Empleado
            {
                IdPersona = Guid.NewGuid(),
                Nombre = "Patricio",
                Apellido = "Toronto",
                CUIL = 20336655445,
                Domicilio = "Irigoyen 633",
                Localidad = localidad,
                Email = "josecoroco@gmail.com",
                Telefono = 1147105566,
                IdEmpleado = Guid.NewGuid(),
                Puesto = "Gerente de Fabricacion",
                FechaIngreso = DateTime.Parse("07/12/2022"),
                //SucursalAsignada = SucursalService.Current.GetDescripcion(sucursal.IdSucursal),
                FechaNac = DateTime.Parse("07/05/2000")
            };

            Empleado empleado2 = new Empleado
            {
                IdPersona = Guid.NewGuid(),
                Nombre = "Leandro",
                Apellido = "Castro",
                CUIL = 20238620745,
                Domicilio = "Gardel 707",
                Localidad = localidad,
                Email = "manuvinccenzo@gmail.com",
                Telefono = 1147177786,
                IdEmpleado = Guid.NewGuid(),
                Puesto = "Gerente de Stock",
                FechaIngreso = DateTime.Parse("07/12/2022"),
                //SucursalAsignada = SucursalService.Current.GetDescripcion(sucursal.IdSucursal),
                FechaNac = DateTime.Parse("07/05/2006")
            };

            Empleado empleado3 = new Empleado
            {
                IdPersona = Guid.NewGuid(),
                Nombre = "Jesica",
                Apellido = "Monal",
                CUIL = 27398550743,
                Domicilio = "San Patricio 1001",
                Localidad = localidad,
                Email = "jess1001@gmail.com",
                Telefono = 1147177786,
                IdEmpleado = Guid.NewGuid(),
                Puesto = "Gerente de Ventas",
                FechaIngreso = DateTime.Parse("07/02/2012"),
                //SucursalAsignada = SucursalService.Current.GetDescripcion(sucursal2.IdSucursal),
                FechaNac = DateTime.Parse("07/05/1992")
            };

            sucursal.EmpleadosAsignados = new List<Empleado> { empleado, empleado2 };
            sucursal2.EmpleadosAsignados = new List<Empleado> { empleado3 };

            SucursalService.Current.Update(sucursal);
            SucursalService.Current.Update(sucursal2);

            EmpleadoService.Current.Add(empleado);
            EmpleadoService.Current.Add(empleado2);
            EmpleadoService.Current.Add(empleado3);


            Console.WriteLine("\n--------EMPLEADOS--------\n");
            Console.WriteLine($"Empleado: {EmpleadoService.Current.GetOne(empleado.IdEmpleado).Nombre}");
            Console.WriteLine($"Empleado: {EmpleadoService.Current.GetOne(empleado2.IdEmpleado).Nombre}");
            Console.WriteLine($"Empleado: {EmpleadoService.Current.GetOne(empleado3.IdEmpleado).Nombre} \n");

            Console.WriteLine("Los empleados existentes son:");
            foreach (var emp in EmpleadoService.Current.GetAll())
            {
                Console.WriteLine($"{emp.Nombre}");
            }

            Console.WriteLine($"\nLos empleados existentes en {localidad.Nombre} son:");
            foreach (var emp in EmpleadoService.Current.GetListByIdLocalidad(localidad.IdLocalidad))
            {
                Console.WriteLine($"{emp.Nombre}");
            }

            cliente.Nombre = "Probando cambio de nombre";
            EmpleadoService.Current.Update(empleado);

            Console.WriteLine($"Empleado: {EmpleadoService.Current.GetOne(empleado.IdEmpleado).Nombre}");

            cliente.Nombre = "José";
            EmpleadoService.Current.Update(empleado);


            EmpleadoService.Current.Disable(empleado2.IdEmpleado);

            Console.WriteLine($"¿Empleado?: {EmpleadoService.Current.GetOne(empleado2.IdEmpleado).Nombre}");

            sucursal.EmpleadosAsignados.Add(empleado);
            sucursal.EmpleadosAsignados.Add(empleado2);
            sucursal2.EmpleadosAsignados.Add(empleado3);

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Proveedor
            Proveedor proveedor = new Proveedor
            {
                IdPersona = Guid.NewGuid(),
                Nombre = "Tatanael",
                Apellido = "Ritol",
                CUIL = 20336655445,
                Domicilio = "Lagos 8833",
                Localidad = localidad,
                Email = "tatarito@gmail.com",
                Telefono = 1147105566,
                IdProveedor = Guid.NewGuid(),
                CondicionFiscal = Proveedor.CondicionFiscal.ResponsableInscripto,
                RazonSocial = "PROD01 S.A.S.",
                //ListadoMP = sucursal,
                Extra = "Proveedor que vende en Palermo"
            };

            Proveedor proveedor2 = new Proveedor
            {
                IdPersona = Guid.NewGuid(),
                Nombre = "Norma",
                Apellido = "Benigna",
                CUIL = 20238620745,
                Domicilio = "Gardel 707",
                Localidad = localidad,
                Email = "normaaa@gmail.com",
                Telefono = 1147177786,
                IdProveedor = Guid.NewGuid(),
                CondicionFiscal = Proveedor.CondicionFiscal.ResponsableInscripto,
                RazonSocial = "MPP03 S.A.",
                //ListadoMP = sucursal,
                Extra = "Conocida de Boulogne"
            };

            ProveedorService.Current.Add(proveedor);
            ProveedorService.Current.Add(proveedor2);


            Console.WriteLine("\n--------Proveedores--------\n");
            Console.WriteLine($"Proveedor: {ProveedorService.Current.GetOne(proveedor.IdProveedor).Nombre}");
            Console.WriteLine($"Proveedor: {ProveedorService.Current.GetOne(proveedor2.IdProveedor).Nombre} \n");

            Console.WriteLine("Los proveedores existentes son:");
            foreach (var prov in ProveedorService.Current.GetAll())
            {
                Console.WriteLine($"{prov.Nombre}");
            }

            Console.WriteLine($"\nLos proveedores existentes en {localidad.Nombre} son:");
            foreach (var prov in ProveedorService.Current.GetListByIdLocalidad(localidad.IdLocalidad))
            {
                Console.WriteLine($"{prov.Nombre}");
            }

            proveedor.Nombre = "Probando cambio de nombre";
            ProveedorService.Current.Update(proveedor);

            Console.WriteLine($"Proveedor: {ProveedorService.Current.GetOne(proveedor.IdProveedor).Nombre}");

            proveedor.Nombre = "Tatanael";
            ProveedorService.Current.Update(proveedor);


            ProveedorService.Current.Disable(proveedor2.IdProveedor);

            Console.WriteLine($"¿Proveedor?: {ProveedorService.Current.GetOne(proveedor2.IdProveedor).Nombre}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Medidas
            Medida medida = new Medida()
            {
                IdMedida = Guid.NewGuid(),
                Categoria = Medida.EnumCategoria.Torso,
                Subcategoria = Medida.EnumSubcategoria.Torso_Hombros,
                Descripcion = "Hombro a Hombro - Laura",
                Unidad = Medida.EnumUnidad.Centimetros,
                Numero = 37
            };

            Medida medida2 = new Medida()
            {
                IdMedida = Guid.NewGuid(),
                Categoria = Medida.EnumCategoria.Torso,
                Subcategoria = Medida.EnumSubcategoria.Torso_Cintura,
                Descripcion = "Cintura - Talle M",
                Unidad = Medida.EnumUnidad.Centimetros,
                Numero = 22
            };

            Medida medida3 = new Medida()
            {
                IdMedida = Guid.NewGuid(),
                Categoria = Medida.EnumCategoria.Torso,
                Subcategoria = Medida.EnumSubcategoria.Torso_Cadera,
                Descripcion = "Cadera - Niño 14 años",
                Unidad = Medida.EnumUnidad.Centimetros,
                Numero = 26
            };

            Medida medida4 = new Medida()
            {
                IdMedida = Guid.NewGuid(),
                Categoria = Medida.EnumCategoria.Cabeza,
                Subcategoria = Medida.EnumSubcategoria.Cabeza_Circunferencia,
                Descripcion = "Cabeza - Gorro mediano",
                Unidad = Medida.EnumUnidad.Centimetros,
                Numero = 26
            };

            Medida medida5 = new Medida()
            {
                IdMedida = Guid.NewGuid(),
                Categoria = Medida.EnumCategoria.Pierna,
                Subcategoria = Medida.EnumSubcategoria.Pierna_CaderaARodilla,
                Descripcion = "Cadera a rodilla - Pollera modelo A",
                Unidad = Medida.EnumUnidad.Centimetros,
                Numero = 33
            };

            MedidaService.Current.Add(medida);
            MedidaService.Current.Add(medida2);
            MedidaService.Current.Add(medida3);
            MedidaService.Current.Add(medida4);

            Console.WriteLine("--------MEDIDAS--------\n");
            Console.WriteLine($"Medida: {MedidaService.Current.GetOne(medida.IdMedida).Descripcion}");
            Console.WriteLine($"Medida: {MedidaService.Current.GetOne(medida2.IdMedida).Descripcion}");
            Console.WriteLine($"Medida: {MedidaService.Current.GetOne(medida3.IdMedida).Descripcion} \n");
            Console.WriteLine($"Medida: {MedidaService.Current.GetOne(medida4.IdMedida).Descripcion} \n");
            Console.WriteLine("Las medidas existentes son:");
            foreach (var med in MedidaService.Current.GetAll())
            {
                Console.WriteLine($"{med.Descripcion}");
            }

            medida.Descripcion = "Probando cambio de nombre";
            MedidaService.Current.Update(medida);

            Console.WriteLine($"Medida: {MedidaService.Current.GetOne(medida.IdMedida).Descripcion}");

            medida.Descripcion = "Hombro a Hombro";
            MedidaService.Current.Update(medida);



            MedidaService.Current.Disable(medida2.IdMedida);

            Console.WriteLine($"¿Medida?: {MedidaService.Current.GetOne(medida2.IdMedida).Descripcion}");


            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Producto Final

            ProductoFinal producto = new ProductoFinal()
            {
                IdProductoFinal = Guid.NewGuid(),
                Codigo = 001,
                Nombre = "Buzo Stylish #03",
                TipoProd = ProductoFinal.TipoProducto.Ropa,
                Categoria = "Buzo",
                Color = new List<string> { "Rojo", "Amarillo" },
                PrecioUnitario = 9950,
                Costo = 6650,
                Medidas = new List<Medida> { medida, medida2, medida3 },
                Extra = "Producto hecho para la juventud."

            };

            ProductoFinal producto2 = new ProductoFinal()
            {
                IdProductoFinal = Guid.NewGuid(),
                Codigo = 002,
                Nombre = "Bufanda Winter #03",
                TipoProd = ProductoFinal.TipoProducto.Ropa,
                Categoria = "Bufanda",
                Color = new List<string> { "Negro", "Azul", "Blanco" },
                PrecioUnitario = 8000,
                Costo = 3900,
                Medidas = new List<Medida> { medida2, medida3 },
                Extra = "Producto personalizado no vendido."

            };

            ProductoFinal producto3 = new ProductoFinal()
            {
                IdProductoFinal = Guid.NewGuid(),
                Codigo = 003,
                Nombre = "Mandala para Relajación",
                TipoProd = ProductoFinal.TipoProducto.Decoracion,
                Categoria = "Buzo",
                Color = new List<string> { "Verde" },
                PrecioUnitario = 6200,
                Costo = 2300,
                Medidas = new List<Medida> { medida }
            };

            ProductoFinalService.Current.Add(producto);
            ProductoFinalService.Current.Add(producto2);
            ProductoFinalService.Current.Add(producto3);

            Console.WriteLine("--------PRODUCTOS FINALES--------\n");
            Console.WriteLine($"Producto final: {ProductoFinalService.Current.GetOne(producto.IdProductoFinal).Nombre}");
            Console.WriteLine($"Producto final: {ProductoFinalService.Current.GetOne(producto2.IdProductoFinal).Nombre}");
            Console.WriteLine($"Producto final: {ProductoFinalService.Current.GetOne(producto3.IdProductoFinal).Nombre} \n");

            Console.WriteLine("Los productos finales existentes son:");
            foreach (var prod in ProductoFinalService.Current.GetAll())
            {
                Console.WriteLine($"{prod.Nombre}");
            }
            Console.Write("\n");

            Console.WriteLine("Los productos finales existentes con la medida1 son:");
            foreach (var prod in ProductoFinalService.Current.GetListByIdMedida(medida.IdMedida))
            {
                Console.WriteLine($"{prod.Nombre}");
            }
            Console.Write("\n");

            producto.Nombre = "Probando cambio de nombre";
            ProductoFinalService.Current.Update(producto);

            Console.WriteLine($"Producto final: {ProductoFinalService.Current.GetOne(producto.IdProductoFinal).Nombre}");

            producto.Nombre = "Buzo Stylish #03";
            ProductoFinalService.Current.Update(producto);



            ProductoFinalService.Current.Disable(producto2.IdProductoFinal);
            Console.Write("\n");
            Console.WriteLine($"¿Producto final? {ProductoFinalService.Current.GetOne(producto2.IdProductoFinal).Nombre}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Producto Final - Medidas

            #region Viejo
            //ProductoFinalMedidas pfmedida1 = new ProductoFinalMedidas
            //{
            //    IdProductoFinalMedidas = Guid.NewGuid(),
            //    Producto = producto,
            //    Medida = medida
            //};

            //ProductoFinalMedidas pfmedida2 = new ProductoFinalMedidas
            //{
            //    IdProductoFinalMedidas = Guid.NewGuid(),
            //    Producto = producto,
            //    Medida = medida2
            //};

            //ProductoFinalMedidas pfmedida3 = new ProductoFinalMedidas
            //{
            //    IdProductoFinalMedidas = Guid.NewGuid(),
            //    Producto = producto,
            //    Medida = medida3
            //};

            //ProductoFinalMedidas pfmedida4 = new ProductoFinalMedidas
            //{
            //    IdProductoFinalMedidas = Guid.NewGuid(),
            //    Producto = producto2,
            //    Medida = medida2
            //};

            //ProductoFinalMedidas pfmedida5 = new ProductoFinalMedidas
            //{
            //    IdProductoFinalMedidas = Guid.NewGuid(),
            //    Producto = producto2,
            //    Medida = medida3
            //};

            //ProductoFinalMedidas pfmedida6 = new ProductoFinalMedidas
            //{
            //    IdProductoFinalMedidas = Guid.NewGuid(),
            //    Producto = producto3,
            //    Medida = medida
            //};


            //ProductoFinalMedidasService.Current.Add(pfmedida1);
            //ProductoFinalMedidasService.Current.Add(pfmedida2);
            //ProductoFinalMedidasService.Current.Add(pfmedida3);
            //ProductoFinalMedidasService.Current.Add(pfmedida4);
            //ProductoFinalMedidasService.Current.Add(pfmedida5);
            //ProductoFinalMedidasService.Current.Add(pfmedida6);

            #endregion

            ProductoFinalMedidasService.Current.CrearListadoMedidas(producto);
            ProductoFinalMedidasService.Current.CrearListadoMedidas(producto2);
            ProductoFinalMedidasService.Current.CrearListadoMedidas(producto3);

            bool esperar = true;

            ProductoFinalMedidas pfmedida1 = ProductoFinalMedidasService.Current.GetOne(Guid.Parse("63D452F4-23E7-4E38-B019-124803E805B6"));
            ProductoFinalMedidas pfmedida2 = ProductoFinalMedidasService.Current.GetOne(Guid.Parse("5099634C-6459-4781-8A44-97833AF2F342"));

            Console.WriteLine("--------PRODUCTO FINAL / MEDIDAS--------\n");
            //Console.WriteLine($"Producto final: {ProductoFinalMedidasService.Current.GetOne(pfmedida1.IdProductoFinalMedidas).Producto.Nombre}");
            //Console.WriteLine($"Producto final: {ProductoFinalMedidasService.Current.GetOne(pfmedida2.IdProductoFinalMedidas).Producto.Nombre}");
            //Console.WriteLine($"Producto final: {ProductoFinalMedidasService.Current.GetOne(pfmedida3.IdProductoFinalMedidas).Producto.Nombre}");
            //Console.WriteLine($"Producto final: {ProductoFinalMedidasService.Current.GetOne(pfmedida4.IdProductoFinalMedidas).Producto.Nombre}");
            //Console.WriteLine($"Producto final: {ProductoFinalMedidasService.Current.GetOne(pfmedida5.IdProductoFinalMedidas).Producto.Nombre}");
            Console.WriteLine($"Producto final: {pfmedida1.Producto.Nombre} \n");
            Console.WriteLine($"Producto final: {pfmedida2.Producto.Nombre} \n");
            Console.WriteLine("Las medidas producto final existentes son:");
            foreach (var pfmed in ProductoFinalMedidasService.Current.GetAll())
            {
                Console.WriteLine($"Pf: {pfmed.Producto.Nombre} - Medida: {pfmed.Medida.Descripcion} {pfmed.Medida.Numero}");
            }

            foreach (var pfmed in ProductoFinalMedidasService.Current.GetListByIdProductoFinal(producto.IdProductoFinal))
            {
                Console.WriteLine($"Pf: {pfmed.Producto.Nombre} - Medida: {pfmed.Medida.Descripcion} {pfmed.Medida.Numero}");
            }

            foreach (var pfmed in ProductoFinalMedidasService.Current.GetListByIdMedida(medida.IdMedida))
            {
                Console.WriteLine($"Pf: {pfmed.Producto.Nombre} - Medida: {pfmed.Medida.Descripcion} {pfmed.Medida.Numero}");
            }
            Console.Write("\n");
            pfmedida1.Producto = producto;
            ProductoFinalMedidasService.Current.Update(pfmedida1);

            Console.WriteLine($"Producto final - Medida update: {ProductoFinalMedidasService.Current.GetOne(pfmedida1.IdProductoFinalMedidas).Producto.Nombre}");

            pfmedida1.Producto = producto2;
            ProductoFinalMedidasService.Current.Update(pfmedida1);



            ProductoFinalMedidasService.Current.Disable(pfmedida2.IdProductoFinalMedidas);
            Console.Write("\n");
            Console.WriteLine($"¿PFM?: {ProductoFinalMedidasService.Current.GetOne(pfmedida2.IdProductoFinalMedidas).IdProductoFinalMedidas}");
            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Materia prima

            MateriaPrima mp = new MateriaPrima()
            {
                IdMateriaPrima = Guid.NewGuid(),
                TipoMP = MateriaPrima.TipoMateriaPrima.Lana,
                Categoria = "Matizado",
                Color = new List<string> { "Dorado", "Marrón" },
                Calidad = MateriaPrima.Calidades.Bien,
                UnidadMedida = MateriaPrima.Unidades.Gramos,
                ProveedorComprado = proveedor,
                StockRecomendado = 900,
                Extra = "Muy bueno para bufandas."

            };

            MateriaPrima mp2 = new MateriaPrima()
            {
                IdMateriaPrima = Guid.NewGuid(),
                TipoMP = MateriaPrima.TipoMateriaPrima.Lana,
                Categoria = "Grueso",
                Color = new List<string> { "Blanco", },
                Calidad = MateriaPrima.Calidades.Bien,
                UnidadMedida = MateriaPrima.Unidades.Gramos,
                ProveedorComprado = proveedor,
                StockRecomendado = 2000,
                Extra = "Útil para fondos en atrapa-sueños."

            };

            MateriaPrima mp3 = new MateriaPrima()
            {
                IdMateriaPrima = Guid.NewGuid(),
                TipoMP = MateriaPrima.TipoMateriaPrima.Hilo,
                Categoria = "Fino",
                Color = new List<string> { "Negro"},
                Calidad = MateriaPrima.Calidades.Bien,
                UnidadMedida = MateriaPrima.Unidades.Kilogramos,
                ProveedorComprado = proveedor2,
                StockRecomendado = 3,
                Extra = "Para hacer muñecos."
            };

            MateriaPrimaService.Current.Add(mp);
            MateriaPrimaService.Current.Add(mp2);
            MateriaPrimaService.Current.Add(mp3);

            Console.WriteLine("--------MEDIDAS--------\n");
            Console.WriteLine($"Materia prima: {MateriaPrimaService.Current.GetOne(mp.IdMateriaPrima).TipoMP}");
            Console.WriteLine($"Materia prima: {MateriaPrimaService.Current.GetOne(mp2.IdMateriaPrima).TipoMP}");
            Console.WriteLine($"Materia prima: {MateriaPrimaService.Current.GetOne(mp3.IdMateriaPrima).TipoMP} \n");
            Console.WriteLine("Las materias primas existentes son:");
            foreach (var materia in MateriaPrimaService.Current.GetAll())
            {
                Console.WriteLine($"{materia.TipoMP}");
            }
            Console.Write("\n");

            foreach (var materia in MateriaPrimaService.Current.GetListByIdProveedor(proveedor.IdProveedor))
            {
                Console.WriteLine($"{materia.TipoMP}");
            }
            Console.Write("\n");

            mp.Categoria = "Probando cambio de nombre";
            MateriaPrimaService.Current.Update(mp);

            Console.WriteLine($"Materia prima: {MateriaPrimaService.Current.GetOne(mp.IdMateriaPrima).Categoria}");

            mp.Categoria = "Matizado";
            MateriaPrimaService.Current.Update(mp);



            MateriaPrimaService.Current.Disable(mp2.IdMateriaPrima);
            Console.Write("\n");
            Console.WriteLine($"¿Medida?: {MateriaPrimaService.Current.GetOne(mp2.IdMateriaPrima).TipoMP}");


            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Stock Materia Prima
            StockMP stockmp1 = new StockMP
            {
                IdStockMP = Guid.NewGuid(),
                //Sucursal = sucursal,
                MateriaPrima = mp,
                Cantidad = 2000
            };

            StockMP stockmp2 = new StockMP
            {
                IdStockMP = Guid.NewGuid(),
                //Sucursal = sucursal,
                MateriaPrima = mp2,
                Cantidad = 1900
            };

            StockMP stockmp3 = new StockMP
            {
                IdStockMP = Guid.NewGuid(),
                //Sucursal = sucursal2,
                MateriaPrima = mp,
                Cantidad = 1700
            };

            sucursal.StockMP = new List<StockMP> { stockmp1, stockmp2 };
            sucursal2.StockMP = new List<StockMP> { stockmp3 };
            SucursalService.Current.Update(sucursal);
            SucursalService.Current.Update(sucursal2);

            StockMPService.Current.Add(stockmp1);
            StockMPService.Current.Add(stockmp2);
            StockMPService.Current.Add(stockmp3);

            StockMPService.Current.AsignarSucursal(stockmp1.IdStockMP, sucursal.IdSucursal);
            StockMPService.Current.AsignarSucursal(stockmp2.IdStockMP, Sucursal.IdSucursal);
            StockMPService.Current.AsignarSucursal(stockmp3.IdStockMP, Sucursal2.IdSucursal);

            Console.WriteLine("--------STOCK MP--------\n");
            Console.WriteLine($"STOCK MP: {StockMPService.Current.GetOne(stockmp1.IdStockMP).Cantidad}");
            Console.WriteLine($"STOCK MP: {StockMPService.Current.GetOne(stockmp2.IdStockMP).Cantidad}");
            Console.WriteLine($"STOCK MP: {StockMPService.Current.GetOne(stockmp3.IdStockMP).Cantidad} \n");
            Console.WriteLine("Los STOCK MP existentes son:");
            foreach (var materia in StockMPService.Current.GetAll())
            {
                Console.WriteLine($"La materia prima {materia.MateriaPrima.TipoMP} tiene {materia.Cantidad} de stock.");
            }
            Console.Write("\n");

            foreach (var materia in StockMPService.Current.GetListByIdSucursal(sucursal.IdSucursal))
            {
                Console.WriteLine($"La materia prima {materia.MateriaPrima.TipoMP} tiene {materia.Cantidad} de stock en la sucursal {sucursal.IdSucursal}.");
            }
            Console.Write("\n");

            foreach (var materia in StockMPService.Current.GetListByIdMateriaPrima(mp.IdMateriaPrima))
            {
                Console.WriteLine($"La materia prima {materia.MateriaPrima.TipoMP} tiene {materia.Cantidad} de stock en la sucursal.");
            }
            Console.Write("\n");

            stockmp1.Cantidad = 99999;
            StockMPService.Current.Update(stockmp1);

            Console.WriteLine($"Stockmp: {StockMPService.Current.GetOne(stockmp1.IdStockMP).Cantidad}");

            stockmp1.Cantidad = 2000;
            StockMPService.Current.Update(stockmp1);



            StockMPService.Current.Disable(stockmp2.IdStockMP);
            Console.Write("\n");
            Console.WriteLine($"¿Stock?: {StockMPService.Current.GetOne(stockmp2.IdStockMP).Cantidad}");
            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Stock Producto Final
            StockPF stockprod1 = new StockPF
            {
                IdStockPF = Guid.NewGuid(),
                //Sucursal = sucursal,
                ProductoFinal = producto,
                Cantidad = 20
            };

            StockPF stockprod2 = new StockPF
            {
                IdStockPF = Guid.NewGuid(),
                //Sucursal = sucursal,
                ProductoFinal = producto2,
                Cantidad = 33
            };

            StockPF stockprod3 = new StockPF
            {
                IdStockPF = Guid.NewGuid(),
                //Sucursal = sucursal2,
                ProductoFinal = producto,
                Cantidad = 14
            };

            sucursal.StockPF = new List<StockPF> { stockprod1, stockprod2 };
            sucursal2.StockPF = new List<StockPF> { stockprod3 };
            SucursalService.Current.Update(sucursal);
            SucursalService.Current.Update(sucursal2);

            StockPFService.Current.Add(stockprod1);
            StockPFService.Current.Add(stockprod2);
            StockPFService.Current.Add(stockprod3);

            StockPFService.Current.AsignarSucursal(stockprod1.IdStockPF, sucursal.IdSucursal);
            StockPFService.Current.AsignarSucursal(stockprod2.IdStockPF, sucursal.IdSucursal);
            StockPFService.Current.AsignarSucursal(stockprod3.IdStockPF, sucursal2.IdSucursal);

            Console.WriteLine("--------STOCK PRODUCTOS FINALES--------\n");
            Console.WriteLine($"STOCK PROD: {StockPFService.Current.GetOne(stockprod1.IdStockPF).Cantidad}");
            Console.WriteLine($"STOCK PROD: {StockPFService.Current.GetOne(stockprod2.IdStockPF).Cantidad}");
            Console.WriteLine($"STOCK PROD: {StockPFService.Current.GetOne(stockprod3.IdStockPF).Cantidad} \n");
            Console.WriteLine("Los STOCK PRODUCTOS FINALES existentes son:");
            foreach (var pro in StockPFService.Current.GetAll())
            {
                Console.WriteLine($"El producto final {pro.ProductoFinal.Nombre} tiene {pro.Cantidad} de stock.");
            }
            Console.Write("\n");

            foreach (var pro in StockPFService.Current.GetListByIdSucursal(sucursal.IdSucursal))
            {
                Console.WriteLine($"El producto final {pro.ProductoFinal.Nombre} tiene {pro.Cantidad} de stock en la sucursal {sucursal.IdSucursal}.");
            }
            Console.Write("\n");

            foreach (var pro in StockPFService.Current.GetListByIdProductoFinal(producto.IdProductoFinal))
            {
                Console.WriteLine($"El producto final {pro.ProductoFinal.Nombre} tiene {pro.Cantidad} de stock.");
            }
            Console.Write("\n");

            stockprod1.Cantidad = 99999;
            StockPFService.Current.Update(stockprod1);

            Console.WriteLine($"Stockproducto: {StockPFService.Current.GetOne(stockprod1.IdStockPF).Cantidad}");

            stockprod1.Cantidad = 20;
            StockPFService.Current.Update(stockprod1);



            StockPFService.Current.Disable(stockprod2.IdStockPF);
            Console.Write("\n");
            Console.WriteLine($"¿Stockpf?: {StockPFService.Current.GetOne(stockprod2.IdStockPF).Cantidad}");
            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Material Usado

            MaterialUsado material1 = new MaterialUsado()
            {
                IdMaterialUsado = Guid.NewGuid(),
                //Producto = producto,
                MateriaPrima = mp,
                CantidadMP = 200
            };

            MaterialUsado material2 = new MaterialUsado()
            {
                IdMaterialUsado = Guid.NewGuid(),
                //Producto = producto,
                MateriaPrima = mp2,
                CantidadMP = 33
            };
            
            MaterialUsado material3 = new MaterialUsado()
            {
                IdMaterialUsado = Guid.NewGuid(),
                //Producto = producto2,
                MateriaPrima = mp,
                CantidadMP = 100
            };

            producto.MaterialUsado = new List<MaterialUsado> { material1, material2 };
            producto2.MaterialUsado = new List<MaterialUsado> { material3 };
            ProductoFinalService.Current.Update(producto);
            ProductoFinalService.Current.Update(producto2);

            MaterialUsadoService.Current.Add(material1);
            MaterialUsadoService.Current.Add(material2);
            MaterialUsadoService.Current.Add(material3);

            MaterialUsadoService.Current.AsignarProductoFinal(material1.IdMaterialUsado, producto.IdProductoFinal);
            MaterialUsadoService.Current.AsignarProductoFinal(material2.IdMaterialUsado, producto.IdProductoFinal);
            MaterialUsadoService.Current.AsignarProductoFinal(material3.IdMaterialUsado, producto2.IdProductoFinal);

            Console.WriteLine("--------MATERIAL USADO--------\n");
            Console.WriteLine($"Producto final: {MaterialUsadoService.Current.GetOne(material1.IdMaterialUsado).MateriaPrima.TipoMP}");
            Console.WriteLine($"Producto final: {MaterialUsadoService.Current.GetOne(material2.IdMaterialUsado).MateriaPrima.TipoMP}");
            Console.WriteLine($"Producto final: {MaterialUsadoService.Current.GetOne(material3.IdMaterialUsado).MateriaPrima.TipoMP} \n");
            Console.WriteLine("Los materiales usados existentes son:");
            foreach (var mater in MaterialUsadoService.Current.GetAll())
            {
                Console.WriteLine($"Pf: ??? con {mater.MateriaPrima.TipoMP} cantidad {mater.CantidadMP}");
            }
            Console.Write("\n");
            Console.WriteLine("Los materiales usados para fabricar el producto 1 son:");
            foreach (var mater in MaterialUsadoService.Current.GetListByIdProductoFinal(producto.IdProductoFinal))
            {
                Console.WriteLine($"MP: {mater.MateriaPrima.TipoMP} cantidad {mater.CantidadMP}");
            }
            Console.Write("\n");
            Console.WriteLine("Los productos finales fabricados con la materia prima 1 son:");
            foreach (var mater in MaterialUsadoService.Current.GetListByIdMateriaPrima(mp.IdMateriaPrima))
            {
                Console.WriteLine($"PF: ??? cantidad {mater.CantidadMP}");
            }
            Console.Write("\n");
            material1.CantidadMP = 777777777;
            MaterialUsadoService.Current.Update(material1);

            Console.WriteLine($"Material usado: {MaterialUsadoService.Current.GetOne(material1.IdMaterialUsado).CantidadMP}");

            material1.CantidadMP = 200;
            MaterialUsadoService.Current.Update(material1);



            MaterialUsadoService.Current.Disable(material2.IdMaterialUsado);
            Console.Write("\n");
            Console.WriteLine($"¿Material usado? {MaterialUsadoService.Current.GetOne(material2.IdMaterialUsado).IdMaterialUsado}");
            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Pedido Personalizado
            PedidoPersonalizado pedperson1 = new PedidoPersonalizado()
            {
                IdPedidoPersonalizado = Guid.NewGuid(),
                Cliente = cliente,
                FechaEmision = DateTime.Now,
                Estado = PedidoPersonalizado.Estados.Determinar,
                Nombre = "Pulóver",
                TipoProd = ProductoFinal.TipoProducto.Ropa,
                Categoria = "Torso",
                Color = new List<string> { "Violeta", "Naranja" },
                Medidas = new List<Medida> { medida, medida2, medida3 },
                Descripcion = "Quiero que sea un pulóver para invierno"
            };

            PedidoPersonalizado pedperson2 = new PedidoPersonalizado()
            {
                IdPedidoPersonalizado = Guid.NewGuid(),
                Cliente = cliente2,
                FechaEmision = DateTime.Now.AddMonths(5),
                Estado = PedidoPersonalizado.Estados.Determinar,
                Nombre = "Muñeco spider-man",
                TipoProd = ProductoFinal.TipoProducto.Juguete,
                Categoria = "Amigurumi",
                Color = new List<string> { "Rojo", "Negro", "Azul", "Blanco" },
                Medidas = new List<Medida> { medida },
                Descripcion = "Es para el cumple de mi hijo."
            };

            PedidoPersonalizadoService.Current.Add(pedperson1);
            PedidoPersonalizadoService.Current.Add(pedperson2);

            Console.WriteLine("--------PEDIDO PERSONALIZADO--------\n");
            Console.WriteLine($"Pedido Personalizado: {PedidoPersonalizadoService.Current.GetOne(pedperson1.IdPedidoPersonalizado).Nombre}");
            Console.WriteLine($"Pedido Personalizado: {PedidoPersonalizadoService.Current.GetOne(pedperson2.IdPedidoPersonalizado).Nombre}");

            Console.WriteLine("Los pedidos personalizados existentes son:");
            foreach (var pedido in PedidoPersonalizadoService.Current.GetAll())
            {
                Console.WriteLine($"Pedido personalizado: {pedido.Nombre}");
            }
            Console.Write("\n");
            Console.WriteLine("Los pedidos personalizados hechos por el cliente 1 son:");
            foreach (var pedido in PedidoPersonalizadoService.Current.GetListByIdCliente(cliente.IdCliente))
            {
                Console.WriteLine($"Pedido personalizado: {pedido.Nombre}");
            }

            Console.Write("\n");
            pedperson1.Nombre = "PRUEBA CAMBIO NOMBRE";
            PedidoPersonalizadoService.Current.Update(pedperson1);

            Console.WriteLine($"Pedido Personalizado: {PedidoPersonalizadoService.Current.GetOne(pedperson1.IdPedidoPersonalizado).Nombre}");

            pedperson1.Nombre = "Pulóver";
            PedidoPersonalizadoService.Current.Update(pedperson1);



            PedidoPersonalizadoService.Current.Disable(pedperson2.IdPedidoPersonalizado);
            Console.Write("\n");
            Console.WriteLine($"¿Pedido Personalizado? {PedidoPersonalizadoService.Current.GetOne(pedperson2.IdPedidoPersonalizado).Nombre}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Pedido Personalizado - Medidas
            #region Viejo
            //PedidoPersonalizadoDetalleMedidas pedpersonmedida1 = new PedidoPersonalizadoDetalleMedidas()
            //{
            //    IdPedidoPersonalizadoDetalleMedidas = Guid.NewGuid(),
            //    Producto = pedperson1,
            //    Medida = medida
            //};

            //PedidoPersonalizadoDetalleMedidas pedpersonmedida2 = new PedidoPersonalizadoDetalleMedidas()
            //{
            //    IdPedidoPersonalizadoDetalleMedidas = Guid.NewGuid(),
            //    Producto = pedperson1,
            //    Medida = medida2
            //};

            //PedidoPersonalizadoDetalleMedidas pedpersonmedida3 = new PedidoPersonalizadoDetalleMedidas()
            //{
            //    IdPedidoPersonalizadoDetalleMedidas = Guid.NewGuid(),
            //    Producto = pedperson1,
            //    Medida = medida3
            //};

            //PedidoPersonalizadoDetalleMedidas pedpersonmedida4 = new PedidoPersonalizadoDetalleMedidas()
            //{
            //    IdPedidoPersonalizadoDetalleMedidas = Guid.NewGuid(),
            //    Producto = pedperson2,
            //    Medida = medida
            //};

            //pedperson1.Medidas = new List<PedidoPersonalizadoDetalleMedidas> { pedpersonmedida1, pedpersonmedida2, pedpersonmedida3 };
            //pedperson2.Medidas = new List<PedidoPersonalizadoDetalleMedidas> { pedpersonmedida4 };

            //PedidoPersonalizadoService.Current.Update(pedperson1);
            //PedidoPersonalizadoService.Current.Update(pedperson2);

            //PedidoPersonalizadoDetalleMedidasService.Current.Add(pedpersonmedida1);
            //PedidoPersonalizadoDetalleMedidasService.Current.Add(pedpersonmedida2);
            //PedidoPersonalizadoDetalleMedidasService.Current.Add(pedpersonmedida3);
            //PedidoPersonalizadoDetalleMedidasService.Current.Add(pedpersonmedida4);
            #endregion

            PedidoPersonalizadoDetalleMedidasService.Current.CrearListadoMedidas(pedperson1);
            PedidoPersonalizadoDetalleMedidasService.Current.CrearListadoMedidas(pedperson2);

            int esperar2 = 0;

            PedidoPersonalizadoDetalleMedidas pedpersonmedida1 = PedidoPersonalizadoDetalleMedidasService.Current.GetOne(Guid.Parse("FC0B6B14-3E1C-42D7-B6BA-0F195962FA75"));
            PedidoPersonalizadoDetalleMedidas pedpersonmedida2 = PedidoPersonalizadoDetalleMedidasService.Current.GetOne(Guid.Parse("52D0CD64-A0C4-422E-A3A5-638753495B9C"));

            Console.WriteLine("--------PEDIDO PERSONALIZADO / MEDIDAS--------\n");
            //Console.WriteLine($"Pedido Personalizado: {PedidoPersonalizadoDetalleMedidasService.Current.GetOne(pedpersonmedida1.IdPedidoPersonalizadoDetalleMedidas).Producto.Nombre}");
            //Console.WriteLine($"Pedido Personalizado: {PedidoPersonalizadoDetalleMedidasService.Current.GetOne(pedpersonmedida2.IdPedidoPersonalizadoDetalleMedidas).Producto.Nombre}");
            Console.WriteLine($"Pedido Personalizado: {pedpersonmedida1.Producto.Nombre}");
            Console.WriteLine($"Pedido Personalizado: {pedpersonmedida2.Producto.Nombre} \n");

            Console.WriteLine("Los pedidos personalizados existentes son:");
            foreach (var pedmedida in PedidoPersonalizadoDetalleMedidasService.Current.GetAll())
            {
                Console.WriteLine($"Pedido: {pedmedida.Producto.Nombre} con {pedmedida.Medida.Descripcion} {pedmedida.Medida.Numero}");
            }
            Console.Write("\n");

            Console.WriteLine("Las medidas utilizadas para fabricar el pedido personalizado 1 son:");
            foreach (var pedmedida in PedidoPersonalizadoDetalleMedidasService.Current.GetListByIdPedidoPersonalizado(pedperson1.IdPedidoPersonalizado))
            {
                Console.WriteLine($"Pedido: {pedmedida.Producto.Nombre} con {pedmedida.Medida.Descripcion} {pedmedida.Medida.Numero}");
            }
            Console.Write("\n");

            Console.WriteLine("Los pedidos personalizados fabricados con la medida 1 son:");
            foreach (var pedmedida in PedidoPersonalizadoDetalleMedidasService.Current.GetListByIdMedida(medida.IdMedida))
            {
                Console.WriteLine($"Pedido: {pedmedida.Producto.Nombre} con {pedmedida.Medida.Descripcion} {pedmedida.Medida.Numero}");
            }
            Console.Write("\n");

            pedpersonmedida1.Producto = pedperson2;
            PedidoPersonalizadoDetalleMedidasService.Current.Update(pedpersonmedida1);

            Console.WriteLine($"Este material usado es del producto: {PedidoPersonalizadoDetalleMedidasService.Current.GetOne(pedpersonmedida1.IdPedidoPersonalizadoDetalleMedidas).Producto.Nombre}");

            pedpersonmedida1.Producto = pedperson1;
            PedidoPersonalizadoDetalleMedidasService.Current.Update(pedpersonmedida1);



            PedidoPersonalizadoDetalleMedidasService.Current.Disable(pedpersonmedida2.IdPedidoPersonalizadoDetalleMedidas);
            Console.Write("\n");
            Console.WriteLine($"¿Material usado? {PedidoPersonalizadoDetalleMedidasService.Current.GetOne(pedpersonmedida2.IdPedidoPersonalizadoDetalleMedidas).IdPedidoPersonalizadoDetalleMedidas}");
            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Proveedor Mercaderia
            ProveedorMercaderia provmerca1 = new ProveedorMercaderia
            {
                IdProveedorMercaderia = Guid.NewGuid(),
                //Proveedor = proveedor,
                Nombre = "Lana naranja gruesa perfumada #05",
                TipoMP = MateriaPrima.TipoMateriaPrima.Lana,
                Categoria = "Lana gruesa",
                Color = new List<string> { "Naranja" },
                PrecioUnitario = 300,
                UnidadMedida = MateriaPrima.Unidades.Gramos,
                FechaLista = DateTime.Today
            };

            ProveedorMercaderia provmerca2 = new ProveedorMercaderia
            {
                IdProveedorMercaderia = Guid.NewGuid(),
                //Proveedor = proveedor,
                Nombre = "Lana violeta gruesa perfumada #06",
                TipoMP = MateriaPrima.TipoMateriaPrima.Lana,
                Categoria = "Lana gruesa",
                Color = new List<string> { "Violeta" },
                PrecioUnitario = 400,
                UnidadMedida = MateriaPrima.Unidades.Gramos,
                FechaLista = DateTime.Today
            };

            ProveedorMercaderia provmerca3 = new ProveedorMercaderia
            {
                IdProveedorMercaderia = Guid.NewGuid(),
                //Proveedor = proveedor,
                Nombre = "Hilo matizado #01",
                TipoMP = MateriaPrima.TipoMateriaPrima.Hilo,
                Categoria = "Matizado",
                Color = new List<string> { "Blanco", "Dorado" },
                PrecioUnitario = 700,
                UnidadMedida = MateriaPrima.Unidades.Gramos,
                FechaLista = DateTime.Today
            };

            ProveedorMercaderia provmerca4 = new ProveedorMercaderia
            {
                IdProveedorMercaderia = Guid.NewGuid(),
                //Proveedor = proveedor2,
                Nombre = "Aguja de madera número 7",
                TipoMP = MateriaPrima.TipoMateriaPrima.Otros,
                Categoria = "Aguja",
                Color = new List<string> { "Marrón" },
                PrecioUnitario = 1300,
                UnidadMedida = MateriaPrima.Unidades.Unidades,
                FechaLista = DateTime.Today
            };

            proveedor.ListadoMP = new List<ProveedorMercaderia> { provmerca1, provmerca2, provmerca3 };
            proveedor2.ListadoMP = new List<ProveedorMercaderia> { provmerca4 };
            ProveedorService.Current.Update(proveedor);
            ProveedorService.Current.Update(proveedor2);

            ProveedorMercaderiaService.Current.Add(provmerca1);
            ProveedorMercaderiaService.Current.Add(provmerca2);
            ProveedorMercaderiaService.Current.Add(provmerca3);
            ProveedorMercaderiaService.Current.Add(provmerca4);

            ProveedorMercaderiaService.Current.AsignarProveedor(provmerca1.IdProveedorMercaderia, proveedor.IdProveedor);
            ProveedorMercaderiaService.Current.AsignarProveedor(provmerca2.IdProveedorMercaderia, proveedor.IdProveedor);
            ProveedorMercaderiaService.Current.AsignarProveedor(provmerca3.IdProveedorMercaderia, proveedor.IdProveedor);
            ProveedorMercaderiaService.Current.AsignarProveedor(provmerca4.IdProveedorMercaderia, proveedor2.IdProveedor);

            Console.WriteLine("--------PROVEEDOR / MERCADERÍAS--------\n");
            Console.WriteLine($"Proveedor Mercaderia: {ProveedorMercaderiaService.Current.GetOne(provmerca1.IdProveedorMercaderia).Nombre}");
            Console.WriteLine($"Proveedor Mercaderia: {ProveedorMercaderiaService.Current.GetOne(provmerca2.IdProveedorMercaderia).Nombre}");
            Console.WriteLine($"Proveedor Mercaderia: {ProveedorMercaderiaService.Current.GetOne(provmerca3.IdProveedorMercaderia).Nombre}");
            Console.WriteLine($"Proveedor Mercaderia: {ProveedorMercaderiaService.Current.GetOne(provmerca4.IdProveedorMercaderia).Nombre} \n");

            Console.WriteLine("Las mercaderías existentes de los proveedores son:");
            foreach (var mercaderia in ProveedorMercaderiaService.Current.GetAll())
            {
                Console.WriteLine($"Producto: {mercaderia.Nombre}");
            }
            Console.Write("\n");

            Console.WriteLine("Las mercaderías existentes del proveedor 1 son:");
            foreach (var mercaderia in ProveedorMercaderiaService.Current.GetListByIdProveedor(proveedor.IdProveedor))
            {
                Console.WriteLine($"Producto: {mercaderia.Nombre} de {proveedor.Nombre}");
            }
            Console.Write("\n");


            provmerca1.Nombre = "PROBANDO NOMBRE NUEVO";
            ProveedorMercaderiaService.Current.Update(provmerca1);

            Console.WriteLine($"Material usado: {ProveedorMercaderiaService.Current.GetOne(provmerca1.IdProveedorMercaderia).Nombre}");

            provmerca1.Nombre = "Lana naranja gruesa perfumada #05";
            ProveedorMercaderiaService.Current.Update(provmerca1);



            ProveedorMercaderiaService.Current.Disable(provmerca2.IdProveedorMercaderia);
            Console.Write("\n");
            Console.WriteLine($"¿Mercadería? {ProveedorMercaderiaService.Current.GetOne(provmerca2.IdProveedorMercaderia).Nombre}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Factura
            Factura factura1 = new Factura
            {
                IdFactura = Guid.NewGuid(),
                Numero = 00304,
                FechaEmision = DateTime.Today,
                FechaInicioActividad = DateTime.Parse(ConfigurationManager.AppSettings["FechaInicioActividad"]),
                CUITEmpresa = Int64.Parse(ConfigurationManager.AppSettings["CUITEmpresa"]),
                RazonSocial = ConfigurationManager.AppSettings["RazonSocialEmpresa"],
                DomicilioEmpresa = ConfigurationManager.AppSettings["DomicilioEmpresa"],
                CondIVAEmpresa = ConfigurationManager.AppSettings["CondIVAEmpresa"],
                CAE = 10245784102545,
                FechaVencimiento = DateTime.Today.AddDays(60),
                Cliente = cliente,
                CondVenta = "Transferencia bancaria",
                PorcenBonifFact = 0,
                Moneda = "ARS"
            };

            Factura factura2 = new Factura
            {
                IdFactura = Guid.NewGuid(),
                Numero = 00305,
                FechaEmision = DateTime.Today.AddDays(3),
                FechaInicioActividad = DateTime.Parse(ConfigurationManager.AppSettings["FechaInicioActividad"].ToString()),
                CUITEmpresa = Int64.Parse(ConfigurationManager.AppSettings["CUITEmpresa"].ToString()),
                RazonSocial = ConfigurationManager.AppSettings["RazonSocialEmpresa"].ToString(),
                DomicilioEmpresa = ConfigurationManager.AppSettings["DomicilioEmpresa"].ToString(),
                CondIVAEmpresa = ConfigurationManager.AppSettings["CondIVAEmpresa"].ToString(),
                CAE = 10245784102546,
                FechaVencimiento = DateTime.Today.AddDays(63),
                Cliente = cliente2,
                CondVenta = "Efectivo",
                PorcenBonifFact = 0,
                Moneda = "ARS"
            };

            FacturaService.Current.Add(factura1);
            FacturaService.Current.Add(factura2);

            Console.WriteLine("--------FACTURAS--------\n");
            Console.WriteLine($"Factura: {FacturaService.Current.GetOne(factura1.IdFactura).Numero}");
            Console.WriteLine($"Factura: {FacturaService.Current.GetOne(factura2.IdFactura).Numero} \n");

            Console.WriteLine("Las facturas existentes de los proveedores son:");
            foreach (var factura in FacturaService.Current.GetAll())
            {
                Console.WriteLine($"Factura: {factura.Numero} de {factura.Cliente.Nombre}");
            }
            Console.Write("\n");

            Console.WriteLine("Las mercaderías existentes del proveedor 1 son:");
            foreach (var factura in FacturaService.Current.GetListByIdCliente(cliente.IdCliente))
            {
                Console.WriteLine($"Factura: {factura.Numero} de {factura.Cliente.Nombre}");
            }
            Console.Write("\n");


            factura1.Numero = 77777777;
            FacturaService.Current.Update(factura1);

            Console.WriteLine($"Factura: {FacturaService.Current.GetOne(factura1.IdFactura).Numero}");

            factura1.Numero = 00304;
            FacturaService.Current.Update(factura1);



            FacturaService.Current.Disable(factura2.IdFactura);
            Console.Write("\n");
            Console.WriteLine($"¿Factura? {FacturaService.Current.GetOne(factura2.IdFactura).Numero}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Factura Detalle
            FacturaDetalle facdetalle1 = new FacturaDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //Factura = factura1,
                ProductoVendido = producto,
                Cantidad = 4,
                PorcenBonifProd = 0
            };
            facdetalle1.BonifProd = FacturaDetalleService.Current.CalcularBonificacion(facdetalle1.ProductoVendido.PrecioUnitario, facdetalle1.PorcenBonifProd);
            facdetalle1.SubtotalDetalle = FacturaDetalleService.Current.CalcularSubtotal(facdetalle1.ProductoVendido.PrecioUnitario, facdetalle1.BonifProd, facdetalle1.Cantidad);

            FacturaDetalle facdetalle2 = new FacturaDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //Factura = factura1,
                ProductoVendido = producto2,
                Cantidad = 7,
                PorcenBonifProd = 15,
            };
            facdetalle1.BonifProd = FacturaDetalleService.Current.CalcularBonificacion(facdetalle2.ProductoVendido.PrecioUnitario, facdetalle2.PorcenBonifProd);
            facdetalle2.SubtotalDetalle = FacturaDetalleService.Current.CalcularSubtotal(facdetalle2.ProductoVendido.PrecioUnitario, facdetalle2.BonifProd, facdetalle2.Cantidad);

            FacturaDetalle facdetalle3 = new FacturaDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //Factura = factura2,
                ProductoVendido = producto,
                Cantidad = 1,
                PorcenBonifProd = 50,
            };
            facdetalle1.BonifProd = FacturaDetalleService.Current.CalcularBonificacion(facdetalle3.ProductoVendido.PrecioUnitario, facdetalle3.PorcenBonifProd);
            facdetalle1.SubtotalDetalle = FacturaDetalleService.Current.CalcularSubtotal(facdetalle3.ProductoVendido.PrecioUnitario, facdetalle3.BonifProd, facdetalle3.Cantidad);

            FacturaDetalle facdetalle4 = new FacturaDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //Factura = factura2,
                ProductoVendido = producto3,
                Cantidad = 10,
                PorcenBonifProd = 33,
            };
            facdetalle1.BonifProd = FacturaDetalleService.Current.CalcularBonificacion(facdetalle4.ProductoVendido.PrecioUnitario, facdetalle4.PorcenBonifProd);
            facdetalle1.SubtotalDetalle = FacturaDetalleService.Current.CalcularSubtotal(facdetalle4.ProductoVendido.PrecioUnitario, facdetalle4.BonifProd, facdetalle4.Cantidad);


            factura1.DetalleProductos = new List<FacturaDetalle> { facdetalle1, facdetalle2 };
            factura2.DetalleProductos = new List<FacturaDetalle> { facdetalle3, facdetalle4 };

            FacturaService.Current.Update(factura1);
            FacturaService.Current.Update(factura2);


            FacturaDetalleService.Current.Add(facdetalle1);
            FacturaDetalleService.Current.Add(facdetalle2);
            FacturaDetalleService.Current.Add(facdetalle3);
            FacturaDetalleService.Current.Add(facdetalle4);

            FacturaDetalleService.Current.AsignarFactura(facdetalle1.IdDetalleComp, factura1.IdFactura);
            FacturaDetalleService.Current.AsignarFactura(facdetalle2.IdDetalleComp, factura1.IdFactura);
            FacturaDetalleService.Current.AsignarFactura(facdetalle3.IdDetalleComp, factura2.IdFactura);
            FacturaDetalleService.Current.AsignarFactura(facdetalle4.IdDetalleComp, factura2.IdFactura);

            Console.WriteLine("--------DETALLES DE FACTURA--------\n");
            Console.WriteLine($"Factura detalle: {FacturaDetalleService.Current.GetOne(facdetalle1.IdDetalleComp).Cantidad}");
            Console.WriteLine($"Factura detalle: {FacturaDetalleService.Current.GetOne(facdetalle2.IdDetalleComp).Cantidad}");
            Console.WriteLine($"Factura detalle: {FacturaDetalleService.Current.GetOne(facdetalle3.IdDetalleComp).Cantidad}");
            Console.WriteLine($"Factura detalle: {FacturaDetalleService.Current.GetOne(facdetalle4.IdDetalleComp).Cantidad} \n");

            Console.WriteLine("Las facturas detalles existentes son:");
            foreach (var facturadet in FacturaDetalleService.Current.GetAll())
            {
                Console.WriteLine($"Se compró {facturadet.Cantidad} {facturadet.ProductoVendido.Nombre}");
            }
            Console.Write("\n");

            Console.WriteLine("El detalle completo de la factura 1 es:");
            foreach (var facturadet in FacturaDetalleService.Current.GetListByIdFactura(factura1.IdFactura))
            {
                Console.WriteLine($"Cliente: {factura1.Cliente.Nombre} compró {facturadet.Cantidad} {facturadet.ProductoVendido.Nombre}");
            }
            Console.Write("\n");


            facdetalle1.Cantidad = 77777777;
            FacturaDetalleService.Current.Update(facdetalle1);

            Console.WriteLine($"Factura detalle: {FacturaDetalleService.Current.GetOne(facdetalle1.IdDetalleComp).Cantidad}");

            facdetalle1.Cantidad = 4;
            FacturaDetalleService.Current.Update(facdetalle1);



            FacturaDetalleService.Current.Disable(facdetalle2.IdDetalleComp);
            Console.Write("\n");
            Console.WriteLine($"¿Factura detalle? {FacturaDetalleService.Current.GetOne(facdetalle2.IdDetalleComp).Cantidad}");


            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Presupuesto
            Presupuesto presu1 = new Presupuesto()
            {
                IdPresupuesto = Guid.NewGuid(),
                EmpleadoSolicitante = empleado,
                FechaSolicitacion = DateTime.Today,
                Asunto = "Falta stock de esta materia prima."
            };

            Presupuesto presu2 = new Presupuesto()
            {
                IdPresupuesto = Guid.NewGuid(),
                EmpleadoSolicitante = empleado,
                FechaSolicitacion = DateTime.Today,
                Asunto = "Se necesita para la fabricación de un producto."
            };

            Presupuesto presu3 = new Presupuesto()
            {
                IdPresupuesto = Guid.NewGuid(),
                EmpleadoSolicitante = empleado2,
                FechaSolicitacion = DateTime.Today,
                Asunto = "Lo pidió el gerente de stock."
            };

            PresupuestoService.Current.Add(presu1);
            PresupuestoService.Current.Add(presu2);
            PresupuestoService.Current.Add(presu3);

            Console.WriteLine("--------PRESUPUESTOS--------\n");
            Console.WriteLine($"Presupuesto: {PresupuestoService.Current.GetOne(presu1.IdPresupuesto).Asunto}");
            Console.WriteLine($"Presupuesto: {PresupuestoService.Current.GetOne(presu2.IdPresupuesto).Asunto}");
            Console.WriteLine($"Presupuesto: {PresupuestoService.Current.GetOne(presu3.IdPresupuesto).Asunto} \n");

            Console.WriteLine("Los presupuestos existentes son:");
            foreach (var pres in PresupuestoService.Current.GetAll())
            {
                Console.WriteLine($"El empleado {pres.EmpleadoSolicitante.Nombre} solicito un presupuesto debido a '{pres.Asunto}'");
            }
            Console.Write("\n");

            Console.WriteLine("Las presupuestos existentes del empleado 1 son:");
            foreach (var pres in PresupuestoService.Current.GetListByIdEmpleado(empleado.IdEmpleado))
            {
                Console.WriteLine($"El empleado {pres.EmpleadoSolicitante.Nombre} solicito un presupuesto debido a '{pres.Asunto}'");
            }
            Console.Write("\n");


            presu1.Asunto = "PROBANDO ASUNTO NUEVO";
            PresupuestoService.Current.Update(presu1);

            Console.WriteLine($"Presupuesto: {PresupuestoService.Current.GetOne(presu1.IdPresupuesto).Asunto}");

            presu1.Asunto = "Falta stock de esta materia prima.";
            PresupuestoService.Current.Update(presu1);



            PresupuestoService.Current.Disable(presu2.IdPresupuesto);
            Console.Write("\n");
            Console.WriteLine($"¿Presupuesto? {PresupuestoService.Current.GetOne(presu2.IdPresupuesto).Asunto}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Presupuesto Detalle
            PresupuestoDetalle presdetalle1 = new PresupuestoDetalle
            {
                IdPedidoDetalle = Guid.NewGuid(),
                //Presupuesto = presu1,
                MateriaPrima = provmerca1,
                Cantidad = 400
            };

            PresupuestoDetalle presdetalle2 = new PresupuestoDetalle
            {
                IdPedidoDetalle = Guid.NewGuid(),
                //Presupuesto = presu1,
                MateriaPrima = provmerca2,
                Cantidad = 500
            };

            PresupuestoDetalle presdetalle3 = new PresupuestoDetalle
            {
                IdPedidoDetalle = Guid.NewGuid(),
                //Presupuesto = presu2,
                MateriaPrima = provmerca1,
                Cantidad = 350
            };

            PresupuestoDetalle presdetalle4 = new PresupuestoDetalle
            {
                IdPedidoDetalle = Guid.NewGuid(),
                //Presupuesto = presu2,
                MateriaPrima = provmerca3,
                Cantidad = 700
            };

            PresupuestoDetalle presdetalle5 = new PresupuestoDetalle
            {
                IdPedidoDetalle = Guid.NewGuid(),
                //Presupuesto = presu3,
                MateriaPrima = provmerca4,
                Cantidad = 10
            };

            presu1.ListadoMP = new List<PresupuestoDetalle> { presdetalle1, presdetalle2 };
            presu2.ListadoMP = new List<PresupuestoDetalle> { presdetalle3, presdetalle4 };
            presu3.ListadoMP = new List<PresupuestoDetalle> { presdetalle5 };

            PresupuestoService.Current.Update(presu1);
            PresupuestoService.Current.Update(presu2);
            PresupuestoService.Current.Update(presu3);


            PresupuestoDetalleService.Current.Add(presdetalle1);
            PresupuestoDetalleService.Current.Add(presdetalle2);
            PresupuestoDetalleService.Current.Add(presdetalle3);
            PresupuestoDetalleService.Current.Add(presdetalle4);
            PresupuestoDetalleService.Current.Add(presdetalle5);

            PresupuestoDetalleService.Current.AsignarPresupuesto(presdetalle1.IdPedidoDetalle, presu1.IdPresupuesto);
            PresupuestoDetalleService.Current.AsignarPresupuesto(presdetalle2.IdPedidoDetalle, presu1.IdPresupuesto);
            PresupuestoDetalleService.Current.AsignarPresupuesto(presdetalle3.IdPedidoDetalle, presu2.IdPresupuesto);
            PresupuestoDetalleService.Current.AsignarPresupuesto(presdetalle4.IdPedidoDetalle, presu2.IdPresupuesto);
            PresupuestoDetalleService.Current.AsignarPresupuesto(presdetalle5.IdPedidoDetalle, presu3.IdPresupuesto);


            Console.WriteLine("--------DETALLES DE PRESUPUESTOS--------\n");
            Console.WriteLine($"Presupuesto detalle: {PresupuestoDetalleService.Current.GetOne(presdetalle1.IdPedidoDetalle).Cantidad}");
            Console.WriteLine($"Presupuesto detalle: {PresupuestoDetalleService.Current.GetOne(presdetalle2.IdPedidoDetalle).Cantidad}");
            Console.WriteLine($"Presupuesto detalle: {PresupuestoDetalleService.Current.GetOne(presdetalle3.IdPedidoDetalle).Cantidad}");
            Console.WriteLine($"Presupuesto detalle: {PresupuestoDetalleService.Current.GetOne(presdetalle4.IdPedidoDetalle).Cantidad}");
            Console.WriteLine($"Presupuesto detalle: {PresupuestoDetalleService.Current.GetOne(presdetalle5.IdPedidoDetalle).Cantidad} \n");

            Console.WriteLine("Los presupuestos detalle existentes son:");
            foreach (var presdet in PresupuestoDetalleService.Current.GetAll())
            {
                Console.WriteLine($"Se solicita {presdet.Cantidad} de {presdet.MateriaPrima.Nombre}");
            }
            Console.Write("\n");

            Console.WriteLine("El detalle completo del presupuesto 1 es:");
            foreach (var presdet in PresupuestoDetalleService.Current.GetListByIdPresupuesto(presu1.IdPresupuesto))
            {
                Console.WriteLine($"Se solicita {presdet.Cantidad} de {presdet.MateriaPrima.Nombre}");
            }
            Console.Write("\n");

            Console.WriteLine("Los detalles de presupuesto que se solicita la mercaderia 1 son:");
            foreach (var presdet in PresupuestoDetalleService.Current.GetListByIdProveedorMercaderia(provmerca1.IdProveedorMercaderia))
            {
                Console.WriteLine($"Se solicita {presdet.Cantidad} de {presdet.MateriaPrima.Nombre}");
            }
            Console.Write("\n");

            presdetalle1.Cantidad = 7777777;
            PresupuestoDetalleService.Current.Update(presdetalle1);

            Console.WriteLine($"Presupuesto detalle: {PresupuestoDetalleService.Current.GetOne(presdetalle1.IdPedidoDetalle).Cantidad}");

            presdetalle1.Cantidad = 300;
            PresupuestoDetalleService.Current.Update(presdetalle1);



            PresupuestoDetalleService.Current.Disable(presdetalle2.IdPedidoDetalle);
            Console.Write("\n");
            Console.WriteLine($"¿Presupuesto detalle? {PresupuestoDetalleService.Current.GetOne(presdetalle2.IdPedidoDetalle).Cantidad}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Orden de Compra
            OrdenCompra ordenc1 = new OrdenCompra()
            {
                IdOrdenCompra = Guid.NewGuid(),
                Numero = 00900,
                FechaEmision = DateTime.Today,
                Proveedor = proveedor,
                EmpleadoSolicitante = empleado,
                DomicilioEmpresa = ConfigurationManager.AppSettings["DomicilioEmpresa"],
                CondIVAEmpresa = ConfigurationManager.AppSettings["CondIVAEmpresa"],
                CondVenta = "Transferencia bancaria",
                IVA = 21,
                Moneda = "ARS",
                Observaciones = "El envío de la mercadería ya esta incluído en el total."
            };

            OrdenCompra ordenc2 = new OrdenCompra()
            {
                IdOrdenCompra = Guid.NewGuid(),
                Numero = 00901,
                FechaEmision = DateTime.Today,
                Proveedor = proveedor2,
                EmpleadoSolicitante = empleado,
                DomicilioEmpresa = ConfigurationManager.AppSettings["DomicilioEmpresa"],
                CondIVAEmpresa = ConfigurationManager.AppSettings["CondIVAEmpresa"],
                CondVenta = "Pagaré a 60 días.",
                IVA = 21,
                Moneda = "ARS",
            };


            OrdenCompraService.Current.Add(ordenc1);
            OrdenCompraService.Current.Add(ordenc2);

            Console.WriteLine("--------ORDEN DE COMPRA--------\n");
            Console.WriteLine($"Orden de compra: {OrdenCompraService.Current.GetOne(ordenc1.IdOrdenCompra).Numero}");
            Console.WriteLine($"Orden de compra: {OrdenCompraService.Current.GetOne(ordenc2.IdOrdenCompra).Numero} \n");

            Console.WriteLine("Las ordenes de compra existentes son:");
            foreach (var oc in OrdenCompraService.Current.GetAll())
            {
                Console.WriteLine($"Orden de compra: {oc.Numero}");
            }
            Console.Write("\n");

            Console.WriteLine("Las ordenes de compra existentes hechos por el empleado 1 son:");
            foreach (var oc in OrdenCompraService.Current.GetListByIdEmpleado(empleado.IdEmpleado))
            {
                Console.WriteLine($"Orden de compra: {oc.Numero}");
            }
            Console.Write("\n");

            Console.WriteLine("Las ordenes de compra existentes hechos por al proveedor 1 son:");
            foreach (var oc in OrdenCompraService.Current.GetListByIdProveedor(proveedor.IdProveedor))
            {
                Console.WriteLine($"Orden de compra: {oc.Numero}");
            }
            Console.Write("\n");


            ordenc1.Numero = 77777777;
            OrdenCompraService.Current.Update(ordenc1);

            Console.WriteLine($"Orden de compra: {OrdenCompraService.Current.GetOne(ordenc1.IdOrdenCompra).Numero}");

            ordenc1.Numero = 00900;
            OrdenCompraService.Current.Update(ordenc1);



            OrdenCompraService.Current.Disable(ordenc2.IdOrdenCompra);
            Console.Write("\n");
            Console.WriteLine($"¿Orden de compra? {OrdenCompraService.Current.GetOne(ordenc2.IdOrdenCompra).Numero}");

            #endregion
            Console.Write("\n");
            Console.WriteLine("///////////////////////////////////////////////////");
            Console.Write("\n");
            #region Orden de Compra Detalle
            OrdenCompraDetalle ocdet1 = new OrdenCompraDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //OrdenCompra = ordenc1,
                Codigo = 3001,
                Producto = provmerca1,
                UnidadMedida = "Gramos",
                Cantidad = 900,
                PrecioUnitario = 35.7f,
                SubtotalDetalle = 900 * 35.7f,
                FechaEntrega = DateTime.Today.AddMonths(2)
            };

            OrdenCompraDetalle ocdet2 = new OrdenCompraDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //OrdenCompra = ordenc1,
                Codigo = 3062,
                Producto = provmerca2,
                UnidadMedida = "Gramos",
                Cantidad = 1200,
                PrecioUnitario = 48f,
                SubtotalDetalle = 1200 * 48f,
                FechaEntrega = DateTime.Today.AddMonths(2)
            };

            OrdenCompraDetalle ocdet3 = new OrdenCompraDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //OrdenCompra = ordenc1,
                Codigo = 1775,
                Producto = provmerca3,
                UnidadMedida = "Gramos",
                Cantidad = 200,
                PrecioUnitario = 133.5f,
                SubtotalDetalle = 200 * 133.5f,
                FechaEntrega = DateTime.Today.AddMonths(2)
            };

            OrdenCompraDetalle ocdet4 = new OrdenCompraDetalle
            {
                IdDetalleComp = Guid.NewGuid(),
                //OrdenCompra = ordenc2,
                Codigo = 33,
                Producto = provmerca4,
                UnidadMedida = "Unidades",
                Cantidad = 17,
                PrecioUnitario = 400f,
                SubtotalDetalle = 17 * 400f,
                FechaEntrega = DateTime.Today.AddMonths(2)
            };

            ordenc1.DetalleProductos = new List<OrdenCompraDetalle> { ocdet1, ocdet2, ocdet3 };
            ordenc2.DetalleProductos = new List<OrdenCompraDetalle> { ocdet4 };

            ordenc1.SubtotalOC = OrdenCompraService.Current.CalcularSubtotal(ordenc1.DetalleProductos);
            ordenc1.SubtotalOCIVA = OrdenCompraService.Current.CalcularSubtotalIVA(ordenc1.SubtotalOC, ordenc1.IVA);
            ordenc1.Total = ordenc1.SubtotalOC + ordenc1.SubtotalOCIVA;

            ordenc2.SubtotalOC = OrdenCompraService.Current.CalcularSubtotal(ordenc2.DetalleProductos);
            ordenc2.SubtotalOCIVA = OrdenCompraService.Current.CalcularSubtotalIVA(ordenc2.SubtotalOC, ordenc2.IVA);
            ordenc2.Total = ordenc2.SubtotalOC + ordenc2.SubtotalOCIVA;

            OrdenCompraService.Current.Update(ordenc1);
            OrdenCompraService.Current.Update(ordenc2);

            OrdenCompraDetalleService.Current.Add(ocdet1);
            OrdenCompraDetalleService.Current.Add(ocdet2);
            OrdenCompraDetalleService.Current.Add(ocdet3);
            OrdenCompraDetalleService.Current.Add(ocdet4);

            OrdenCompraDetalleService.Current.AsignarOrdenCompra(ocdet1.IdDetalleComp, ordenc1.IdOrdenCompra);
            OrdenCompraDetalleService.Current.AsignarOrdenCompra(ocdet2.IdDetalleComp, ordenc1.IdOrdenCompra);
            OrdenCompraDetalleService.Current.AsignarOrdenCompra(ocdet3.IdDetalleComp, ordenc1.IdOrdenCompra);
            OrdenCompraDetalleService.Current.AsignarOrdenCompra(ocdet4.IdDetalleComp, ordenc2.IdOrdenCompra);

            Console.WriteLine("--------DETALLE DE ORDENES DE COMPRA--------\n");
            Console.WriteLine($"Orden de compra detalle: {OrdenCompraDetalleService.Current.GetOne(ocdet1.IdDetalleComp).Codigo}");
            Console.WriteLine($"Orden de compra detalle: {OrdenCompraDetalleService.Current.GetOne(ocdet2.IdDetalleComp).Codigo}");
            Console.WriteLine($"Orden de compra detalle: {OrdenCompraDetalleService.Current.GetOne(ocdet3.IdDetalleComp).Codigo}");
            Console.WriteLine($"Orden de compra detalle: {OrdenCompraDetalleService.Current.GetOne(ocdet4.IdDetalleComp).Codigo} \n");

            Console.WriteLine("Las ordenes de compra detalle existentes son:");
            foreach (var oc in OrdenCompraDetalleService.Current.GetAll())
            {
                Console.WriteLine($"Orden de compra detalle: {oc.Codigo}");
            }
            Console.Write("\n");

            Console.WriteLine("El detalle de la orden de compra 1 es:");
            foreach (var oc in OrdenCompraDetalleService.Current.GetListByIdOrdenCompra(ordenc1.IdOrdenCompra))
            {
                Console.WriteLine($"Orden de compra detalle: {oc.Codigo}");
            }
            Console.Write("\n");

            Console.WriteLine("Los detalles de orden de compra que aparece la mercadería 1 son:");
            foreach (var oc in OrdenCompraDetalleService.Current.GetListByIdProveedorMercaderia(provmerca1.IdProveedorMercaderia))
            {
                Console.WriteLine($"Orden de compra: {oc.Codigo}");
            }
            Console.Write("\n");


            ocdet1.Codigo = 77777777;
            OrdenCompraDetalleService.Current.Update(ocdet1);

            Console.WriteLine($"Orden de compra: {OrdenCompraDetalleService.Current.GetOne(ocdet1.IdDetalleComp).Codigo}");

            ocdet1.Codigo = 3001;
            OrdenCompraDetalleService.Current.Update(ocdet1);



            OrdenCompraDetalleService.Current.Disable(ocdet2.IdDetalleComp);
            Console.Write("\n");
            Console.WriteLine($"¿Orden de compra detalle? {OrdenCompraDetalleService.Current.GetOne(ocdet2.IdDetalleComp).Codigo}");


            #endregion
            Console.Write("\n");
            */
        }

    }


}
