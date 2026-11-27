import os
from reportlab.lib.pagesizes import letter
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.platypus import (
    SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, HRFlowable, KeepTogether
)
from reportlab.pdfgen import canvas

class NumberedCanvas(canvas.Canvas):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, **kwargs)
        self._saved_page_states = []

    def showPage(self):
        self._saved_page_states.append(dict(self.__dict__))
        self._startPage()

    def save(self):
        num_pages = len(self._saved_page_states)
        for state in self._saved_page_states:
            self.__dict__.update(state)
            self.draw_page_decorations(num_pages)
            super().showPage()
        super().save()

    def draw_page_decorations(self, page_count):
        self.saveState()
        self.setFont("Helvetica", 8)
        self.setFillColor(colors.HexColor("#64748b"))
        
        # Header (pages > 1)
        if self._pageNumber > 1:
            self.drawString(54, 750, "IST Cordillera | Programación Web I - AA01 | Registro de Uso de IA y Fuentes")
            self.setStrokeColor(colors.HexColor("#cbd5e1"))
            self.setLineWidth(0.5)
            self.line(54, 742, 558, 742)
            
        # Footer
        footer_text = f"Página {self._pageNumber} de {page_count}"
        self.drawRightString(558, 36, footer_text)
        self.drawString(54, 36, "Módulo Integral de Autenticación y Seguridad - Mantenimiento Automotriz")
        self.setStrokeColor(colors.HexColor("#cbd5e1"))
        self.setLineWidth(0.5)
        self.line(54, 48, 558, 48)
        
        self.restoreState()

def build_pdf():
    out_dir = r"C:\Users\josue\.gemini\antigravity\scratch\AutenticacionSegura"
    pdf_path = os.path.join(out_dir, "Documento_Uso_IA_Prompts_Fuentes.pdf")
    
    doc = SimpleDocTemplate(
        pdf_path,
        pagesize=letter,
        leftMargin=54,
        rightMargin=54,
        topMargin=54,
        bottomMargin=54
    )
    
    styles = getSampleStyleSheet()
    
    primary_color = colors.HexColor("#0f172a") # Slate 900
    accent_color = colors.HexColor("#0284c7")  # Sky 600
    dark_gray = colors.HexColor("#334155")     # Slate 700
    border_color = colors.HexColor("#cbd5e1")  # Slate 300
    bg_light = colors.HexColor("#f8fafc")      # Slate 50
    
    title_style = ParagraphStyle(
        'DocTitle',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=18,
        leading=22,
        textColor=primary_color,
        alignment=1, # Center
        spaceAfter=6
    )
    
    subtitle_style = ParagraphStyle(
        'DocSubtitle',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=12,
        leading=16,
        textColor=accent_color,
        alignment=1,
        spaceAfter=15
    )
    
    h1_style = ParagraphStyle(
        'DocH1',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=13,
        leading=17,
        textColor=primary_color,
        spaceBefore=12,
        spaceAfter=6,
        keepWithNext=True
    )

    body_style = ParagraphStyle(
        'DocBody',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=9.5,
        leading=13.5,
        textColor=dark_gray,
        spaceAfter=6
    )

    table_header_style = ParagraphStyle(
        'TableHeader',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=8.5,
        leading=11,
        textColor=colors.white,
        alignment=1
    )

    table_cell_style = ParagraphStyle(
        'TableCell',
        parent=styles['Normal'],
        fontName='Helvetica',
        fontSize=8,
        leading=11,
        textColor=dark_gray
    )

    table_cell_bold = ParagraphStyle(
        'TableCellBold',
        parent=styles['Normal'],
        fontName='Helvetica-Bold',
        fontSize=8,
        leading=11,
        textColor=primary_color
    )

    story = []
    
    # Header Institucional
    story.append(Paragraph("INSTITUTO SUPERIOR TECNOLÓGICO CORDILLERA", title_style))
    story.append(Paragraph("CARRERA DE DESARROLLO DE SOFTWARE &bull; PROGRAMACIÓN WEB I", subtitle_style))
    story.append(HRFlowable(width="100%", thickness=1.5, color=accent_color, spaceAfter=12))
    
    # Metadata Box
    meta_data = [
        [Paragraph("<b>Actividad:</b> AA01 - Actividad Autónoma 1", table_cell_style),
         Paragraph("<b>Bimestre:</b> Primer Bimestre (B1)", table_cell_style)],
        [Paragraph("<b>Tema:</b> Módulo Integral de Autenticación y Seguridad", table_cell_style),
         Paragraph("<b>Caso de Estudio:</b> Mantenimiento Automotriz", table_cell_style)],
        [Paragraph("<b>Estudiante:</b> Josué Lucas &bull; <b>Paralelo:</b> 3BM", table_cell_style),
         Paragraph("<b>Tecnología:</b> ASP.NET Core MVC &bull; SQL Server", table_cell_style)]
    ]
    t_meta = Table(meta_data, colWidths=[250, 254])
    t_meta.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,-1), bg_light),
        ('BOX', (0,0), (-1,-1), 0.5, border_color),
        ('INNERGRID', (0,0), (-1,-1), 0.5, border_color),
        ('TOPPADDING', (0,0), (-1,-1), 5),
        ('BOTTOMPADDING', (0,0), (-1,-1), 5),
        ('LEFTPADDING', (0,0), (-1,-1), 8),
        ('RIGHTPADDING', (0,0), (-1,-1), 8),
    ]))
    story.append(t_meta)
    story.append(Spacer(1, 10))
    
    # 1. Declaración
    story.append(Paragraph("1. Declaración del Uso de Inteligencia Artificial", h1_style))
    story.append(Paragraph(
        "En cumplimiento con las normas de integridad académica establecidas en la guía de la actividad AA01, se declara que se utilizó como herramienta de apoyo un asistente basado en modelos de lenguaje (Antigravity con arquitectura Gemini de Google DeepMind). La herramienta fue empleada para asistir en la estructuración de la arquitectura de tres capas, generación de código base, configuración de seguridad en ASP.NET Core Identity y diseño de interfaces Razor. Todo el código resultante fue exhaustivamente revisado, corregido, compilado y probado de forma local por el estudiante.",
        body_style
    ))
    
    # 2. Registro de Prompts y Finalidad
    story.append(Paragraph("2. Registro Detallado de Prompts, Finalidad y Componentes Asistidos", h1_style))
    
    prompts_table_data = [
        [Paragraph("Prompt / Interacción", table_header_style), 
         Paragraph("Finalidad Técnica", table_header_style), 
         Paragraph("Componente Apoyado", table_header_style)],
         
        [Paragraph('"Analiza todo este archivo y dime qué debo hacer."', table_cell_bold),
         Paragraph("Comprensión integral de la rúbrica, requisitos obligatorios, arquitectura de 3 capas y los 14 casos de prueba.", table_cell_style),
         Paragraph("Planificación general del proyecto y matriz de entregables.", table_cell_style)],
         
        [Paragraph('"Diseñar la estructura de solución en 3 capas desacopladas para ASP.NET Core MVC."', table_cell_bold),
         Paragraph("Crear los proyectos independientes .Data, .Business y .Web en la solución, garantizando el aislamiento de responsabilidades.", table_cell_style),
         Paragraph("Arquitectura de software y configuración de csproj / referencias de proyectos.", table_cell_style)],

        [Paragraph('"Configurar ApplicationDbContext con ASP.NET Core Identity y Data Seeding para Administrador y Cliente."', table_cell_bold),
         Paragraph("Establecer el modelo de persistencia en SQL Server, personalización de usuario con nombre completo y estado activo, y creación del admin inicial.", table_cell_style),
         Paragraph("Capa de Datos: ApplicationUser, ApplicationDbContext, DbInitializer.", table_cell_style)],

        [Paragraph('"Implementar IEmailService con MailKit para envío real SMTP de restablecimiento de contraseña."', table_cell_bold),
         Paragraph("Configuración de envío de correo real evitando simulaciones por consola, con token cifrado y plantilla HTML responsiva.", table_cell_style),
         Paragraph("Capa de Negocio e Infraestructura de Correo: EmailService, EmailSettings.", table_cell_style)],

        [Paragraph('"Implementar UserService y AuthService con reglas de bloqueo (Lockout) y protección del último Administrador."', table_cell_bold),
         Paragraph("Aplicar reglas de negocio estrictas: validación de usuario activo, rechazo a degradar/desactivar al único admin activo y gestión de tokens seguros.", table_cell_style),
         Paragraph("Capa de Negocio: AuthService, UserService, DTOs y ServiceResult.", table_cell_style)],

        [Paragraph('"Crear controladores MVC, vistas Razor con Bootstrap 5 y navegación dinámica según el rol del usuario."', table_cell_bold),
         Paragraph("Diseñar la interfaz de usuario moderna para el caso Mantenimiento Automotriz, login con opción recordarme, cambio de clave y panel admin.", table_cell_style),
         Paragraph("Capa de Presentación: AccountController, AdminController, Vistas Razor.", table_cell_style)]
    ]
    
    t_prompts = Table(prompts_table_data, colWidths=[150, 184, 170])
    t_prompts.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,0), primary_color),
        ('BOX', (0,0), (-1,-1), 0.5, border_color),
        ('INNERGRID', (0,0), (-1,-1), 0.5, border_color),
        ('TOPPADDING', (0,0), (-1,-1), 4),
        ('BOTTOMPADDING', (0,0), (-1,-1), 4),
        ('LEFTPADDING', (0,0), (-1,-1), 6),
        ('RIGHTPADDING', (0,0), (-1,-1), 6),
        ('ROWBACKGROUNDS', (0,1), (-1,-1), [colors.white, bg_light])
    ]))
    story.append(t_prompts)
    story.append(Spacer(1, 10))
    
    # 3. Correcciones y Verificaciones Propias
    story.append(Paragraph("3. Correcciones Propias y Verificación Crítica", h1_style))
    story.append(Paragraph(
        "Durante el proceso de desarrollo asistido, se identificaron y solucionaron diversos retos técnicos mediante criterio propio:",
        body_style
    ))
    
    verif_points = [
        "<b>Corrección de compatibilidad de paquetes NuGet:</b> Inicialmente el gestor de paquetes intentó instalar Entity Framework Core versión 11.0.0 incompatible con el framework base. Se corrigió manualmente fijando la versión 9.0.2 compatible tanto para EF Core como para ASP.NET Core Identity.",
        "<b>Ajuste de dependencias en Capa de Negocio:</b> Para desacoplar el uso de SignInManager y HttpContext sin violar la arquitectura de 3 capas, se integró el FrameworkReference a Microsoft.AspNetCore.App en el proyecto de biblioteca de clases.",
        "<b>Solución de ambigüedad en MailKit / MimeKit:</b> Se resolvió el error de conversión de tipos entre MimeMessage y la interfaz ISendRequest ajustando la referencia explícita del paquete MimeKit 4.10.0.",
        "<b>Garantía de Regla Crítica del Administrador:</b> Se añadió una verificación previa en <code>ToggleUserStatusAsync</code> y <code>ChangeUserRoleAsync</code> consultando la cantidad de administradores con <code>EstaActivo == true</code> para impedir dejar el sistema sin administradores activos.",
        "<b>Protección de Secretos:</b> Se aisló toda información sensible fuera del archivo appsettings.json, documentando la configuración de claves SMTP mediante <code>dotnet user-secrets</code>."
    ]
    for pt in verif_points:
        story.append(Paragraph(f"&bull; {pt}", body_style))
        
    story.append(Spacer(1, 10))
    
    # 4. Fuentes Consultadas
    story.append(Paragraph("4. Fuentes y Referencias Oficiales Consultadas", h1_style))
    sources_data = [
        [Paragraph("Fuente / Referencia Oficial", table_header_style), 
         Paragraph("Descripción y Aporte al Módulo", table_header_style)],
         
        [Paragraph("<b>Microsoft Learn:</b> Introduction to Identity on ASP.NET Core", table_cell_style),
         Paragraph("Fundamentos de autenticación basada en cookies, configuración de PasswordHasher (PBKDF2) y esquema de tablas de Identity.", table_cell_style)],
         
        [Paragraph("<b>Microsoft Learn:</b> Account confirmation and password recovery in ASP.NET Core", table_cell_style),
         Paragraph("Implementación del ciclo de vida de tokens seguros mediante DataProtectionTokenProviderOptions y Url.Action.", table_cell_style)],

        [Paragraph("<b>MailKit Documentation:</b> Jeffrey Stedfast (MimeKit & MailKit)", table_cell_style),
         Paragraph("Configuración del cliente SMTP seguro con StartTLS y autenticación con contraseñas de aplicación para envío real.", table_cell_style)],

        [Paragraph("<b>OWASP Foundation:</b> Authentication & Password Storage Cheat Sheet", table_cell_style),
         Paragraph("Políticas de seguridad: mensajes genéricos de error, políticas de bloqueo contra fuerza bruta (Lockout) y atributos de cookies seguras (HttpOnly, Secure, SameSite).", table_cell_style)]
    ]
    t_sources = Table(sources_data, colWidths=[200, 304])
    t_sources.setStyle(TableStyle([
        ('BACKGROUND', (0,0), (-1,0), primary_color),
        ('BOX', (0,0), (-1,-1), 0.5, border_color),
        ('INNERGRID', (0,0), (-1,-1), 0.5, border_color),
        ('TOPPADDING', (0,0), (-1,-1), 4),
        ('BOTTOMPADDING', (0,0), (-1,-1), 4),
        ('LEFTPADDING', (0,0), (-1,-1), 6),
        ('RIGHTPADDING', (0,0), (-1,-1), 6),
        ('ROWBACKGROUNDS', (0,1), (-1,-1), [colors.white, bg_light])
    ]))
    story.append(t_sources)
    
    doc.build(story, canvasmaker=NumberedCanvas)
    print("PDF generated successfully at:", pdf_path)

if __name__ == "__main__":
    build_pdf()
