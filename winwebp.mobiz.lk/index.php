
<?php
// Get current download count
$countFile = __DIR__ . '/data/download_count.txt';
$downloadCount = file_exists($countFile) ? (int)file_get_contents($countFile) : 540;
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    
    <!-- Primary SEO Meta Tags -->
    <title>Winwebp - Free WebP Converter for Windows | Convert PNG, JPG, GIF, BMP, TIFF to WebP Instantly</title>
    <meta name="description" content="Download Winwebp - the fastest free WebP converter for Windows. Batch convert PNG, JPG, GIF, BMP, TIFF to WebP with one click. Right-click integration, custom presets, resize options. Perfect for web developers & social media creators.">
    <meta name="keywords" content="webp converter, png to webp, jpg to webp, gif to webp, bmp to webp, tiff to webp, free webp converter, windows webp converter, batch webp converter, image optimizer, web performance tools, social media image optimizer, winwebp">
    <meta name="author" content="Mobiz International Pvt Ltd">
    <meta name="robots" content="index, follow">
    <link rel="canonical" href="https://winwebp.mobiz.lk/">
    
    <!-- Open Graph / Facebook -->
    <meta property="og:type" content="website">
    <meta property="og:url" content="https://winwebp.mobiz.lk/">
    <meta property="og:title" content="Winwebp - Free WebP Converter for Windows">
    <meta property="og:description" content="The fastest free WebP converter. Batch convert images, right-click integration, custom presets. Download now for Windows.">
    <meta property="og:image" content="https://winwebp.mobiz.lk/img/winwebp-screenshot.webp">
    <meta property="og:image:width" content="1200">
    <meta property="og:image:height" content="630">
    <meta property="og:image:type" content="image/webp">
    <meta property="og:site_name" content="Winwebp">
    <meta property="og:locale" content="en_US">

    <!-- Twitter -->
    <meta name="twitter:card" content="summary_large_image">
    <meta name="twitter:url" content="https://winwebp.mobiz.lk/">
    <meta name="twitter:title" content="Winwebp - Free WebP Converter for Windows">
    <meta name="twitter:description" content="Convert PNG, JPG, GIF, BMP, TIFF to WebP instantly. Free forever. No watermarks. No limits.">
    <meta name="twitter:image" content="https://winwebp.mobiz.lk/img/winwebp-screenshot.webp">
    
    <!-- Structured Data / Schema.org -->
    <script type="application/ld+json">
    {
        "@context": "https://schema.org",
        "@type": "SoftwareApplication",
        "name": "Winwebp",
        "operatingSystem": ["Windows 10", "Windows 11"],
        "softwareRequirements": "Microsoft .NET Desktop Runtime 9",
        "applicationCategory": "MultimediaApplication",
        "offers": {
            "@type": "Offer",
            "price": "0",
            "priceCurrency": "USD"
        },
        "aggregateRating": {
            "@type": "AggregateRating",
            "ratingValue": "4.9",
            "ratingCount": "<?php echo $downloadCount; ?>"
        },
        "description": "Free WebP converter for Windows. Convert PNG, JPG, GIF, BMP, TIFF images to WebP format with batch processing, quality control, and right-click integration.",
        "downloadUrl": "https://winwebp.mobiz.lk/",
        "softwareVersion": "1.1.0",
        "author": {
            "@type": "Organization",
            "name": "Mobiz International Pvt Ltd",
            "url": "https://mobiz.lk"
        }
    }
    </script>
    
    <!-- FAQ Schema -->
    <script type="application/ld+json">
    {
        "@context": "https://schema.org",
        "@type": "FAQPage",
        "mainEntity": [
            {
                "@type": "Question",
                "name": "Is Winwebp really free?",
                "acceptedAnswer": {
                    "@type": "Answer",
                    "text": "Yes! Winwebp is 100% free forever. No trials, no watermarks, no hidden fees. We believe everyone deserves access to professional-grade image optimization tools."
                }
            },
            {
                "@type": "Question",
                "name": "What image formats can Winwebp convert?",
                "acceptedAnswer": {
                    "@type": "Answer",
                    "text": "Winwebp converts PNG, JPG, JPEG, GIF, BMP, TIFF, and TIF images to WebP format. It supports batch conversion of multiple files at once."
                }
            },
            {
                "@type": "Question",
                "name": "Does Winwebp work on Mac?",
                "acceptedAnswer": {
                    "@type": "Answer",
                    "text": "Winwebp is currently available for Windows 10/11 with right-click context menu integration. A macOS version is coming soon."
                }
            },
            {
                "@type": "Question",
                "name": "Why do I need to enter my email to download?",
                "acceptedAnswer": {
                    "@type": "Answer",
                    "text": "We send you a secure, time-limited download link rather than hosting a public file that could be tampered with or abused. This ensures you always get the authentic installer directly from us. If you opt in to the newsletter, we'll only send occasional update notifications — never spam. We never sell or share your email with third parties."
                }
            },
            {
                "@type": "Question",
                "name": "What is .NET Desktop Runtime 9 and why does Winwebp need it?",
                "acceptedAnswer": {
                    "@type": "Answer",
                    "text": "Winwebp is built with Microsoft .NET 9, a trusted framework used by millions of applications. The installer will automatically download and install the .NET Desktop Runtime 9 for you. If it fails due to network issues, you can download it manually from Microsoft (64-bit, Windows 10/11) and then run the Winwebp installer again."
                }
            }
        ]
    }
    </script>
    
    <!-- Google tag (gtag.js) -->
    <script async src="https://www.googletagmanager.com/gtag/js?id=G-YR76EH2QTR"></script>
    <script>
      window.dataLayer = window.dataLayer || [];
      function gtag(){dataLayer.push(arguments);}
      gtag('js', new Date());
      gtag('config', 'G-YR76EH2QTR');
    </script>

    <!-- Favicon -->
    <link rel="icon" type="image/x-icon" href="favicon.ico">

    <!-- Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=DM+Sans:ital,opsz,wght@0,9..40,300;0,9..40,400;0,9..40,500;0,9..40,600;0,9..40,700;0,9..40,800&family=JetBrains+Mono:wght@400;500&display=swap" rel="stylesheet">
    
    <style>
        :root {
            --bg-body: #F5FAF6;
            --bg-white: #FFFFFF;
            --bg-soft: #E8F5E9;
            --bg-muted: #C8E6C9;
            --primary: #4CAF50;
            --primary-dark: #388E3C;
            --primary-light: #E8F5E9;
            --primary-glow: rgba(76, 175, 80, 0.2);
            --secondary: #2E7D32;
            --secondary-light: #C8E6C9;
            --success: #4CAF50;
            --success-light: #E8F5E9;
            --warning: #F59E0B;
            --error: #EF4444;
            --error-light: #FEE2E2;
            --text-primary: #1B5E20;
            --text-secondary: #3C463C;
            --text-muted: #78887A;
            --border: #C8E6C9;
            --border-light: #E8F5E9;
            --gradient-main: linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%);
            --gradient-soft: linear-gradient(135deg, rgba(76, 175, 80, 0.08) 0%, rgba(46, 125, 50, 0.08) 100%);
            --shadow-sm: 0 1px 2px rgba(0, 0, 0, 0.04);
            --shadow-md: 0 4px 12px rgba(0, 0, 0, 0.06);
            --shadow-lg: 0 12px 40px rgba(0, 0, 0, 0.08);
            --shadow-xl: 0 20px 60px rgba(0, 0, 0, 0.12);
            --shadow-glow: 0 8px 40px rgba(76, 175, 80, 0.15);
        }
        
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        
        html {
            scroll-behavior: smooth;
        }
        
        body {
            font-family: 'DM Sans', -apple-system, sans-serif;
            background: var(--bg-body);
            color: var(--text-primary);
            line-height: 1.6;
            overflow-x: hidden;
        }
        
        /* Subtle Background Pattern */
        .bg-pattern {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            pointer-events: none;
            z-index: 0;
            background: 
                radial-gradient(circle at 20% 10%, rgba(76, 175, 80, 0.06) 0%, transparent 40%),
                radial-gradient(circle at 80% 90%, rgba(46, 125, 50, 0.05) 0%, transparent 40%);
        }
        
        .container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 0 24px;
            position: relative;
            z-index: 1;
        }
        
        /* Navigation */
        nav {
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            z-index: 100;
            padding: 16px 0;
            background: rgba(255, 255, 255, 0.85);
            backdrop-filter: blur(20px);
            border-bottom: 1px solid var(--border-light);
        }
        
        nav .container {
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        
        .logo {
            display: flex;
            align-items: center;
            gap: 12px;
            text-decoration: none;
        }
        
        .logo-icon {
            width: 44px;
            height: 44px;
            background: var(--gradient-main);
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 800;
            font-size: 18px;
            color: white;
            box-shadow: var(--shadow-glow);
        }
        
        .logo-text {
            font-size: 24px;
            font-weight: 700;
            color: var(--text-primary);
        }
        
        .logo-text span {
            background: var(--gradient-main);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
        }
        
        .nav-links {
            display: flex;
            gap: 36px;
            list-style: none;
        }
        
        .nav-links a {
            color: var(--text-secondary);
            text-decoration: none;
            font-weight: 500;
            font-size: 15px;
            transition: color 0.3s;
        }
        
        .nav-links a:hover {
            color: var(--primary);
        }
        
        .btn {
            display: inline-flex;
            align-items: center;
            gap: 10px;
            padding: 14px 28px;
            border-radius: 12px;
            font-weight: 600;
            font-size: 15px;
            text-decoration: none;
            transition: all 0.3s ease;
            cursor: pointer;
            border: none;
            font-family: inherit;
        }
        
        .btn-primary {
            background: var(--gradient-main);
            color: white;
            box-shadow: var(--shadow-glow);
        }
        
        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 12px 50px rgba(76, 175, 80, 0.25);
        }
        
        .btn-secondary {
            background: var(--bg-white);
            color: var(--text-primary);
            border: 1px solid var(--border);
            box-shadow: var(--shadow-sm);
        }
        
        .btn-secondary:hover {
            background: var(--bg-soft);
            border-color: var(--primary);
        }
        
        .btn-icon {
            width: 20px;
            height: 20px;
        }
        
        .btn:disabled {
            opacity: 0.6;
            cursor: not-allowed;
            transform: none !important;
        }
        
        /* Hero Section */
        .hero {
            min-height: 100vh;
            display: flex;
            align-items: center;
            padding: 120px 0 80px;
            position: relative;
        }
        
        .hero-content {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 80px;
            align-items: center;
        }
        
        .hero-badge {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 10px 18px;
            background: var(--success-light);
            border-radius: 100px;
            font-size: 14px;
            font-weight: 600;
            color: var(--success);
            margin-bottom: 24px;
        }
        
        .hero-badge .dot {
            width: 8px;
            height: 8px;
            background: var(--success);
            border-radius: 50%;
            animation: pulse 2s infinite;
        }
        
        @keyframes pulse {
            0%, 100% { opacity: 1; transform: scale(1); }
            50% { opacity: 0.7; transform: scale(1.1); }
        }
        
        h1 {
            font-size: clamp(44px, 5vw, 64px);
            font-weight: 800;
            line-height: 1.1;
            margin-bottom: 24px;
            letter-spacing: -0.03em;
            color: var(--text-primary);
        }
        
        h1 .gradient {
            background: var(--gradient-main);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
        }
        
        .hero-description {
            font-size: 19px;
            color: var(--text-secondary);
            margin-bottom: 40px;
            max-width: 520px;
            line-height: 1.7;
        }
        
        .hero-cta {
            display: flex;
            gap: 16px;
            flex-wrap: wrap;
            margin-bottom: 56px;
        }
        
        .hero-stats {
            display: flex;
            gap: 48px;
        }
        
        .stat {
            text-align: left;
        }
        
        .stat-value {
            font-size: 36px;
            font-weight: 800;
            color: var(--primary);
        }
        
        .stat-label {
            font-size: 14px;
            color: var(--text-muted);
            text-transform: uppercase;
            letter-spacing: 0.05em;
            font-weight: 500;
        }
        
        /* App Preview */
        .hero-visual {
            position: relative;
        }
        
        .app-preview {
            background: var(--bg-white);
            border: 1px solid var(--border);
            border-radius: 24px;
            padding: 8px;
            box-shadow: var(--shadow-lg), var(--shadow-glow);
            transform: perspective(1000px) rotateY(-5deg) rotateX(2deg);
            transition: transform 0.5s ease;
        }
        
        .app-preview:hover {
            transform: perspective(1000px) rotateY(0deg) rotateX(0deg);
        }
        
        .app-window {
            background: var(--bg-body);
            border-radius: 18px;
            overflow: hidden;
        }
        
        .window-header {
            display: flex;
            align-items: center;
            gap: 8px;
            padding: 16px 20px;
            background: var(--bg-white);
            border-bottom: 1px solid var(--border-light);
        }
        
        .window-dot {
            width: 12px;
            height: 12px;
            border-radius: 50%;
        }
        
        .window-dot.red { background: #FF5F56; }
        .window-dot.yellow { background: #FFBD2E; }
        .window-dot.green { background: #27C93F; }
        
        .window-title {
            flex: 1;
            text-align: center;
            font-size: 13px;
            color: var(--text-muted);
            font-weight: 600;
        }
        
        .window-body {
            padding: 32px;
        }
        
        .drop-zone {
            border: 2px dashed var(--border);
            border-radius: 16px;
            padding: 48px;
            text-align: center;
            background: var(--bg-white);
            transition: all 0.3s;
        }
        
        .drop-zone:hover {
            border-color: var(--primary);
            background: var(--primary-light);
        }
        
        .drop-zone-icon {
            width: 72px;
            height: 72px;
            margin: 0 auto 20px;
            background: var(--gradient-main);
            border-radius: 20px;
            display: flex;
            align-items: center;
            justify-content: center;
            box-shadow: var(--shadow-glow);
        }
        
        .drop-zone-icon svg {
            width: 36px;
            height: 36px;
            color: white;
        }
        
        .drop-zone-text {
            font-size: 18px;
            font-weight: 700;
            color: var(--text-primary);
            margin-bottom: 6px;
        }
        
        .drop-zone-hint {
            font-size: 14px;
            color: var(--text-muted);
        }
        
        .preview-features {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 12px;
            margin-top: 24px;
        }
        
        .preview-feature {
            background: var(--bg-white);
            padding: 18px 16px;
            border-radius: 14px;
            text-align: center;
            border: 1px solid var(--border-light);
            box-shadow: var(--shadow-sm);
        }
        
        .preview-feature-icon {
            font-size: 28px;
            margin-bottom: 8px;
        }
        
        .preview-feature-text {
            font-size: 13px;
            color: var(--text-secondary);
            font-weight: 600;
        }
        
        /* Features Section */
        .features {
            padding: 120px 0;
            position: relative;
        }
        
        .section-header {
            text-align: center;
            max-width: 700px;
            margin: 0 auto 80px;
        }
        
        .section-label {
            display: inline-block;
            padding: 10px 20px;
            background: var(--primary-light);
            border-radius: 100px;
            font-size: 14px;
            font-weight: 700;
            color: var(--primary);
            margin-bottom: 20px;
            text-transform: uppercase;
            letter-spacing: 0.08em;
        }
        
        h2 {
            font-size: clamp(32px, 4vw, 48px);
            font-weight: 800;
            margin-bottom: 20px;
            letter-spacing: -0.02em;
            color: var(--text-primary);
        }
        
        .section-description {
            font-size: 18px;
            color: var(--text-secondary);
            line-height: 1.7;
        }
        
        .features-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 24px;
        }
        
        .feature-card {
            background: var(--bg-white);
            border: 1px solid var(--border-light);
            border-radius: 20px;
            padding: 36px 32px;
            transition: all 0.4s ease;
            position: relative;
            box-shadow: var(--shadow-sm);
        }
        
        .feature-card:hover {
            transform: translateY(-8px);
            border-color: var(--primary);
            box-shadow: var(--shadow-lg), var(--shadow-glow);
        }
        
        .feature-icon {
            width: 60px;
            height: 60px;
            background: var(--gradient-soft);
            border-radius: 16px;
            display: flex;
            align-items: center;
            justify-content: center;
            margin-bottom: 24px;
            font-size: 30px;
        }
        
        .feature-card h3 {
            font-size: 20px;
            font-weight: 700;
            margin-bottom: 12px;
            color: var(--text-primary);
        }
        
        .feature-card p {
            color: var(--text-secondary);
            font-size: 15px;
            line-height: 1.7;
        }
        
        /* Why WebP Section */
        .why-webp {
            padding: 120px 0;
            background: var(--bg-white);
            position: relative;
        }
        
        .comparison-grid {
            display: grid;
            grid-template-columns: 1fr auto 1fr;
            gap: 40px;
            align-items: center;
            margin-top: 60px;
        }
        
        .format-card {
            background: var(--bg-body);
            border: 1px solid var(--border);
            border-radius: 24px;
            padding: 48px 40px;
            text-align: center;
            box-shadow: var(--shadow-sm);
        }
        
        .format-card.webp {
            border-color: var(--primary);
            box-shadow: var(--shadow-lg), var(--shadow-glow);
            background: var(--bg-white);
        }
        
        .format-icon {
            width: 88px;
            height: 88px;
            margin: 0 auto 28px;
            border-radius: 22px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 28px;
            font-weight: 800;
            font-family: 'JetBrains Mono', monospace;
        }
        
        .format-card.old .format-icon {
            background: var(--bg-muted);
            color: var(--text-muted);
        }
        
        .format-card.webp .format-icon {
            background: var(--gradient-main);
            color: white;
        }
        
        .format-name {
            font-size: 22px;
            font-weight: 700;
            margin-bottom: 8px;
            color: var(--text-primary);
        }
        
        .format-size {
            font-size: 52px;
            font-weight: 800;
            margin: 20px 0;
        }
        
        .format-card.old .format-size {
            color: var(--text-muted);
        }
        
        .format-card.webp .format-size {
            color: var(--primary);
        }
        
        .format-label {
            font-size: 13px;
            color: var(--text-muted);
            text-transform: uppercase;
            letter-spacing: 0.08em;
            font-weight: 600;
        }
        
        .vs-badge {
            width: 64px;
            height: 64px;
            background: var(--bg-white);
            border: 2px solid var(--border);
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 800;
            font-size: 16px;
            color: var(--text-muted);
            box-shadow: var(--shadow-md);
        }
        
        .savings-callout {
            text-align: center;
            margin-top: 56px;
            padding: 40px;
            background: var(--gradient-soft);
            border-radius: 24px;
            border: 1px solid var(--border-light);
        }
        
        .savings-callout .big {
            font-size: 72px;
            font-weight: 800;
            background: var(--gradient-main);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
        }
        
        .savings-callout p {
            font-size: 18px;
            color: var(--text-secondary);
            margin-top: 8px;
        }
        
        /* Use Cases Section */
        .use-cases {
            padding: 120px 0;
        }
        
        .use-cases-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 24px;
        }
        
        .use-case-card {
            background: var(--bg-white);
            border: 1px solid var(--border-light);
            border-radius: 20px;
            padding: 40px;
            display: flex;
            gap: 28px;
            transition: all 0.3s;
            box-shadow: var(--shadow-sm);
        }
        
        .use-case-card:hover {
            border-color: var(--secondary);
            transform: translateX(8px);
            box-shadow: var(--shadow-lg);
        }
        
        .use-case-icon {
            width: 72px;
            height: 72px;
            background: var(--gradient-soft);
            border-radius: 18px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 36px;
            flex-shrink: 0;
        }
        
        .use-case-content h3 {
            font-size: 22px;
            font-weight: 700;
            margin-bottom: 12px;
            color: var(--text-primary);
        }
        
        .use-case-content p {
            color: var(--text-secondary);
            font-size: 15px;
            line-height: 1.7;
        }
        
        /* Download Section */
        .download {
            padding: 120px 0;
            background: var(--bg-white);
            position: relative;
            overflow: hidden;
        }
        
        .download::before {
            content: '';
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            width: 900px;
            height: 900px;
            background: radial-gradient(circle, rgba(76, 175, 80, 0.06) 0%, transparent 60%);
            pointer-events: none;
        }
        
        .download-content {
            text-align: center;
            position: relative;
        }
        
        .download-cards {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 32px;
            max-width: 800px;
            margin: 60px auto 0;
        }
        
        .download-card {
            background: var(--bg-body);
            border: 1px solid var(--border);
            border-radius: 24px;
            padding: 48px 40px;
            text-align: center;
            transition: all 0.3s;
        }
        
        .download-card:hover {
            transform: translateY(-8px);
            border-color: var(--primary);
            box-shadow: var(--shadow-lg), var(--shadow-glow);
        }
        
        .download-card .os-icon {
            width: 80px;
            height: 80px;
            margin: 0 auto 24px;
            background: var(--bg-white);
            border-radius: 20px;
            display: flex;
            align-items: center;
            justify-content: center;
            border: 1px solid var(--border-light);
            box-shadow: var(--shadow-sm);
        }
        
        .download-card .os-icon svg {
            width: 44px;
            height: 44px;
            color: var(--text-primary);
        }
        
        .download-card h3 {
            font-size: 26px;
            font-weight: 700;
            margin-bottom: 8px;
            color: var(--text-primary);
        }
        
        .download-card .version {
            font-size: 14px;
            color: var(--text-muted);
            margin-bottom: 28px;
            font-family: 'JetBrains Mono', monospace;
        }
        
        .download-card .btn {
            width: 100%;
            justify-content: center;
        }
        
        .download-note {
            margin-top: 56px;
            padding: 28px 36px;
            background: var(--success-light);
            border-radius: 18px;
            border: 1px solid rgba(76, 175, 80, 0.2);
            display: inline-flex;
            align-items: center;
            gap: 20px;
        }
        
        .download-note .icon {
            width: 52px;
            height: 52px;
            background: var(--success);
            border-radius: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }
        
        .download-note .icon svg {
            width: 26px;
            height: 26px;
            color: white;
        }
        
        .download-note p {
            text-align: left;
            font-size: 15px;
        }
        
        .download-note strong {
            display: block;
            font-size: 17px;
            margin-bottom: 4px;
            color: var(--text-primary);
        }
        
        .download-note span {
            color: var(--text-secondary);
        }
        
        /* FAQ Section */
        .faq {
            padding: 120px 0;
        }
        
        .faq-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 24px;
            margin-top: 60px;
        }
        
        .faq-item {
            background: var(--bg-white);
            border: 1px solid var(--border-light);
            border-radius: 18px;
            padding: 32px;
            box-shadow: var(--shadow-sm);
        }
        
        .faq-item h3 {
            font-size: 17px;
            font-weight: 700;
            margin-bottom: 12px;
            color: var(--text-primary);
        }
        
        .faq-item p {
            color: var(--text-secondary);
            font-size: 15px;
            line-height: 1.7;
        }
        
        /* Footer */
        footer {
            padding: 60px 0 40px;
            border-top: 1px solid var(--border-light);
            background: var(--bg-white);
        }
        
        .footer-content {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 24px;
        }
        
        .footer-brand {
            display: flex;
            align-items: center;
            gap: 20px;
        }
        
        .footer-brand p {
            color: var(--text-muted);
            font-size: 14px;
        }
        
        .footer-links {
            display: flex;
            gap: 32px;
        }
        
        .footer-links a {
            color: var(--text-secondary);
            text-decoration: none;
            font-size: 14px;
            font-weight: 500;
            transition: color 0.3s;
        }
        
        .footer-links a:hover {
            color: var(--primary);
        }
        
        .footer-bottom {
            margin-top: 40px;
            padding-top: 24px;
            border-top: 1px solid var(--border-light);
            text-align: center;
            color: var(--text-muted);
            font-size: 14px;
        }
        
        .footer-bottom a {
            color: var(--primary);
            text-decoration: none;
            font-weight: 500;
        }
        
        /* Modal Styles */
        .modal-overlay {
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(15, 23, 42, 0.6);
            backdrop-filter: blur(8px);
            display: flex;
            align-items: center;
            justify-content: center;
            z-index: 1000;
            opacity: 0;
            visibility: hidden;
            transition: all 0.3s ease;
            padding: 24px;
        }
        
        .modal-overlay.active {
            opacity: 1;
            visibility: visible;
        }
        
        .modal {
            background: var(--bg-white);
            border-radius: 24px;
            width: 100%;
            max-width: 480px;
            padding: 48px 40px;
            box-shadow: var(--shadow-xl);
            transform: translateY(20px) scale(0.95);
            transition: all 0.3s ease;
        }
        
        .modal-overlay.active .modal {
            transform: translateY(0) scale(1);
        }
        
        .modal-close {
            position: absolute;
            top: 20px;
            right: 20px;
            width: 40px;
            height: 40px;
            border: none;
            background: var(--bg-soft);
            border-radius: 10px;
            cursor: pointer;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: all 0.2s;
        }
        
        .modal-close:hover {
            background: var(--bg-muted);
        }
        
        .modal-close svg {
            width: 20px;
            height: 20px;
            color: var(--text-secondary);
        }
        
        .modal-icon {
            width: 80px;
            height: 80px;
            background: var(--gradient-main);
            border-radius: 20px;
            margin: 0 auto 28px;
            display: flex;
            align-items: center;
            justify-content: center;
            box-shadow: var(--shadow-glow);
        }
        
        .modal-icon svg {
            width: 40px;
            height: 40px;
            color: white;
        }
        
        .modal h3 {
            font-size: 28px;
            font-weight: 800;
            text-align: center;
            margin-bottom: 12px;
            color: var(--text-primary);
        }
        
        .modal p {
            text-align: center;
            color: var(--text-secondary);
            margin-bottom: 32px;
            font-size: 16px;
            line-height: 1.6;
        }
        
        .form-group {
            margin-bottom: 20px;
        }
        
        .form-group label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            color: var(--text-primary);
            margin-bottom: 8px;
        }
        
        .form-group input[type="email"],
        .form-group input[type="text"] {
            width: 100%;
            padding: 16px 20px;
            border: 2px solid var(--border);
            border-radius: 12px;
            font-size: 16px;
            font-family: inherit;
            transition: all 0.2s;
            background: var(--bg-body);
        }
        
        .form-group input:focus {
            outline: none;
            border-color: var(--primary);
            background: var(--bg-white);
            box-shadow: 0 0 0 4px var(--primary-glow);
        }
        
        .form-group input.error {
            border-color: var(--error);
            background: var(--error-light);
        }
        
        .form-error {
            color: var(--error);
            font-size: 13px;
            margin-top: 8px;
            display: none;
        }
        
        .form-error.visible {
            display: block;
        }
        
        .checkbox-group {
            display: flex;
            align-items: flex-start;
            gap: 12px;
            margin-bottom: 28px;
        }
        
        .checkbox-group input[type="checkbox"] {
            width: 22px;
            height: 22px;
            margin-top: 2px;
            accent-color: var(--primary);
            cursor: pointer;
        }
        
        .checkbox-group label {
            font-size: 14px;
            color: var(--text-secondary);
            cursor: pointer;
            line-height: 1.5;
        }
        
        .checkbox-group label strong {
            color: var(--text-primary);
        }
        
        .modal .btn {
            width: 100%;
            justify-content: center;
            padding: 18px 28px;
            font-size: 16px;
        }
        
        .modal-success {
            text-align: center;
        }
        
        .modal-success .success-icon {
            width: 80px;
            height: 80px;
            background: var(--success-light);
            border-radius: 50%;
            margin: 0 auto 28px;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        
        .modal-success .success-icon svg {
            width: 40px;
            height: 40px;
            color: var(--success);
        }
        
        .modal-success h3 {
            color: var(--success);
        }
        
        .hidden {
            display: none !important;
        }
        
        /* Loading Spinner */
        .spinner {
            width: 20px;
            height: 20px;
            border: 2px solid rgba(255,255,255,0.3);
            border-top-color: white;
            border-radius: 50%;
            animation: spin 0.8s linear infinite;
        }
        
        @keyframes spin {
            to { transform: rotate(360deg); }
        }
        
        /* Responsive */
        @media (max-width: 1024px) {
            .hero-content {
                grid-template-columns: 1fr;
                text-align: center;
            }
            
            .hero-description {
                margin-left: auto;
                margin-right: auto;
            }
            
            .hero-cta {
                justify-content: center;
            }
            
            .hero-stats {
                justify-content: center;
            }
            
            .hero-visual {
                max-width: 600px;
                margin: 0 auto;
            }
            
            .app-preview {
                transform: none;
            }
            
            .features-grid {
                grid-template-columns: repeat(2, 1fr);
            }
            
            .comparison-grid {
                grid-template-columns: 1fr;
                gap: 24px;
            }
            
            .vs-badge {
                display: none;
            }
        }
        
        @media (max-width: 900px) {
            .download-cards {
                grid-template-columns: 1fr 1fr !important;
            }
        }

        @media (max-width: 768px) {
            .nav-links {
                display: none;
            }

            .features-grid,
            .use-cases-grid,
            .download-cards,
            .faq-grid {
                grid-template-columns: 1fr !important;
            }
            
            .hero-stats {
                flex-direction: column;
                gap: 24px;
            }
            
            .stat {
                text-align: center;
            }
            
            .preview-features {
                grid-template-columns: 1fr;
            }
            
            .footer-content {
                flex-direction: column;
                text-align: center;
            }
            
            .footer-links {
                flex-wrap: wrap;
                justify-content: center;
            }
            
            .download-note {
                flex-direction: column;
                text-align: center;
            }
            
            .download-note p {
                text-align: center;
            }
            
            .modal {
                padding: 36px 28px;
            }
        }
        
        /* Animation on scroll */
        .fade-up {
            opacity: 0;
            transform: translateY(30px);
            transition: all 0.8s ease;
        }
        
        .fade-up.visible {
            opacity: 1;
            transform: translateY(0);
        }
    </style>
</head>
<body>
    <div class="bg-pattern"></div>
    
    <!-- Navigation -->
    <nav>
        <div class="container">
            <a href="#" class="logo">
                <img src="img/logo.png" alt="Winwebp Logo" style="width: 44px; height: 44px; border-radius: 12px;">
                <span class="logo-text">Win<span>webp</span></span>
            </a>
            <ul class="nav-links">
                <li><a href="#features">Features</a></li>
                <li><a href="#why-webp">Why WebP</a></li>
                <li><a href="#use-cases">Use Cases</a></li>
                <li><a href="#faq">FAQ</a></li>
            </ul>
            <a href="#download" class="btn btn-primary">
                <svg class="btn-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"/>
                </svg>
                Download Free
            </a>
        </div>
    </nav>
    
    <!-- Hero Section -->
    <section class="hero">
        <div class="container">
            <div class="hero-content">
                <div class="hero-text">
                    <div class="hero-badge">
                        <span class="dot"></span>
                        100% Free Forever
                    </div>
                    <h1>
                        Convert Images to <span class="gradient">WebP</span> in Seconds
                    </h1>
                    <p class="hero-description">
                        The fastest, free WebP converter for Windows. Batch convert PNG, JPG, GIF, BMP, TIFF to WebP with one click. Right-click integration, custom presets, and zero quality loss.
                    </p>
                    <div class="hero-cta">
                        <button onclick="openDownloadModal('windows', 'bundled')" class="btn btn-primary">
                            <svg class="btn-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"/>
                            </svg>
                            Download for Windows
                        </button>
                        <button disabled class="btn btn-secondary" style="opacity: 0.6; cursor: default;">
                            <svg class="btn-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"/>
                            </svg>
                            Mac — Coming Soon
                        </button>
                    </div>
                    <div class="hero-stats">
                        <div class="stat">
                            <div class="stat-value" id="download-count"><?php echo number_format($downloadCount); ?>+</div>
                            <div class="stat-label">Downloads</div>
                        </div>
                        <div class="stat">
                            <div class="stat-value">4.9★</div>
                            <div class="stat-label">User Rating</div>
                        </div>
                        <div class="stat">
                            <div class="stat-value">$0</div>
                            <div class="stat-label">Forever Free</div>
                        </div>
                    </div>
                </div>
                <div class="hero-visual">
                    <div class="app-preview">
                        <img src="img/winwebp-screenshot.webp" alt="Winwebp - Free WebP Converter for Windows" style="width: 100%; border-radius: 18px; display: block;">
                    </div>
                </div>
            </div>
        </div>
    </section>
    
    <!-- Features Section -->
    <section class="features" id="features">
        <div class="container">
            <div class="section-header fade-up">
                <span class="section-label">Features</span>
                <h2>Everything You Need for Perfect WebP Conversion</h2>
                <p class="section-description">Professional-grade image conversion with an interface so simple, anyone can use it.</p>
            </div>
            <div class="features-grid">
                <div class="feature-card fade-up">
                    <div class="feature-icon">🖱️</div>
                    <h3>Right-Click Convert</h3>
                    <p>Convert images directly from Windows Explorer. Right-click any image and select "Convert to WebP" — it converts silently in the background with a notification when done.</p>
                </div>
                <div class="feature-card fade-up">
                    <div class="feature-icon">📦</div>
                    <h3>Batch Processing</h3>
                    <p>Select hundreds of images and convert them all at once. Process entire folders in seconds with consistent quality settings.</p>
                </div>
                <div class="feature-card fade-up">
                    <div class="feature-icon">🎚️</div>
                    <h3>Quality Control</h3>
                    <p>Fine-tune compression with our quality slider (1-100). Choose lossless mode for pixel-perfect conversions when quality matters most.</p>
                </div>
                <div class="feature-card fade-up">
                    <div class="feature-icon">📐</div>
                    <h3>Smart Resize</h3>
                    <p>Resize images on-the-fly: by percentage, max dimensions, or exact size. Perfect for creating thumbnails or optimizing for specific platforms.</p>
                </div>
                <div class="feature-card fade-up">
                    <div class="feature-icon">💾</div>
                    <h3>Custom Presets</h3>
                    <p>Save your favorite settings as presets. One-click access to "Social Media", "Thumbnail", "High Quality" and your own custom configurations.</p>
                </div>
                <div class="feature-card fade-up">
                    <div class="feature-icon">🖥️</div>
                    <h3>Windows Native</h3>
                    <p>Native app for Windows 10/11 with a beautiful modern interface and powerful features. macOS version coming soon.</p>
                </div>
            </div>
        </div>
    </section>
    
    <!-- Why WebP Section -->
    <section class="why-webp" id="why-webp">
        <div class="container">
            <div class="section-header fade-up">
                <span class="section-label">Why WebP?</span>
                <h2>Smaller Files. Faster Websites. Better SEO.</h2>
                <p class="section-description">WebP delivers superior compression without sacrificing image quality. It's the image format the modern web demands.</p>
            </div>
            <div class="fade-up" style="margin-top: 60px;">
                <div style="border-radius: 24px; overflow: hidden; box-shadow: var(--shadow-lg); border: 1px solid var(--border);">
                    <img src="img/comparison-sample.webp" alt="PNG vs WebP comparison - same quality, 96% smaller file" style="width: 100%; display: block;">
                </div>
                <div style="display: flex; justify-content: center; gap: 48px; margin-top: 24px;">
                    <div style="text-align: center;">
                        <div style="font-size: 14px; color: var(--text-muted); text-transform: uppercase; letter-spacing: 0.08em; font-weight: 600;">Original PNG</div>
                        <div style="font-size: 36px; font-weight: 800; color: var(--text-muted);">2.94 MB</div>
                    </div>
                    <div style="display: flex; align-items: center; font-size: 24px; font-weight: 800; color: var(--text-muted);">→</div>
                    <div style="text-align: center;">
                        <div style="font-size: 14px; color: var(--text-muted); text-transform: uppercase; letter-spacing: 0.08em; font-weight: 600;">WebP Output</div>
                        <div style="font-size: 36px; font-weight: 800; color: var(--primary);">122 KB</div>
                    </div>
                </div>
            </div>
            <div class="savings-callout fade-up">
                <div class="big">96% Smaller</div>
                <p>Real conversion result with Winwebp — no visible quality loss</p>
            </div>
        </div>
    </section>
    
    <!-- Use Cases Section -->
    <section class="use-cases" id="use-cases">
        <div class="container">
            <div class="section-header fade-up">
                <span class="section-label">Use Cases</span>
                <h2>Built for Creators Who Move Fast</h2>
                <p class="section-description">Whether you're optimizing a website or posting to Instagram, Winwebp has you covered.</p>
            </div>
            <div class="use-cases-grid">
                <div class="use-case-card fade-up">
                    <div class="use-case-icon">🌐</div>
                    <div class="use-case-content">
                        <h3>Web Developers</h3>
                        <p>Boost your Core Web Vitals and PageSpeed scores. WebP images load faster, improving user experience and SEO rankings. Batch convert entire asset folders in seconds.</p>
                    </div>
                </div>
                <div class="use-case-card fade-up">
                    <div class="use-case-icon">📱</div>
                    <div class="use-case-content">
                        <h3>Social Media Managers</h3>
                        <p>Create platform-optimized images with built-in presets for Instagram, Twitter, Facebook, and LinkedIn. Smaller files = faster uploads and better engagement.</p>
                    </div>
                </div>
                <div class="use-case-card fade-up">
                    <div class="use-case-icon">🛒</div>
                    <div class="use-case-content">
                        <h3>E-commerce Teams</h3>
                        <p>Optimize thousands of product images without losing quality. Faster-loading product pages mean higher conversion rates and happier customers.</p>
                    </div>
                </div>
                <div class="use-case-card fade-up">
                    <div class="use-case-icon">✍️</div>
                    <div class="use-case-content">
                        <h3>Bloggers & Content Creators</h3>
                        <p>Stop wasting time with online converters. Drag, drop, done. Get back to creating content instead of waiting for uploads.</p>
                    </div>
                </div>
            </div>
        </div>
    </section>
    
    <!-- Download Section -->
    <section class="download" id="download">
        <div class="container">
            <div class="download-content">
                <div class="section-header fade-up">
                    <span class="section-label">Download</span>
                    <h2>Get Winwebp Free — No Catch</h2>
                    <p class="section-description">No trials. No watermarks. No subscriptions. Just a powerful tool that works.</p>
                </div>
                <div class="download-cards" style="grid-template-columns: repeat(3, 1fr); max-width: 1000px;">
                    <div class="download-card fade-up" style="border-color: var(--primary); position: relative;">
                        <div style="position: absolute; top: -12px; left: 50%; transform: translateX(-50%); background: var(--gradient-main); color: white; font-size: 12px; font-weight: 700; padding: 4px 16px; border-radius: 100px; text-transform: uppercase; letter-spacing: 0.05em; white-space: nowrap;">Recommended</div>
                        <div class="os-icon">
                            <svg viewBox="0 0 24 24" fill="currentColor">
                                <path d="M0 3.449L9.75 2.1v9.451H0m10.949-9.602L24 0v11.4H10.949M0 12.6h9.75v9.451L0 20.699M10.949 12.6H24V24l-12.9-1.801"/>
                            </svg>
                        </div>
                        <h3>Windows</h3>
                        <div class="version">v1.2.0 • Windows 10/11</div>
                        <div style="font-size: 13px; color: var(--text-muted); margin-bottom: 20px; line-height: 1.5;">Includes .NET Runtime 9<br>Works offline — no internet needed</div>
                        <button onclick="openDownloadModal('windows', 'bundled')" class="btn btn-primary">
                            <svg class="btn-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"/>
                            </svg>
                            Download Full Setup
                        </button>
                        <div style="font-size: 12px; color: var(--text-muted); margin-top: 12px;">~65 MB</div>
                    </div>
                    <div class="download-card fade-up">
                        <div class="os-icon">
                            <svg viewBox="0 0 24 24" fill="currentColor">
                                <path d="M0 3.449L9.75 2.1v9.451H0m10.949-9.602L24 0v11.4H10.949M0 12.6h9.75v9.451L0 20.699M10.949 12.6H24V24l-12.9-1.801"/>
                            </svg>
                        </div>
                        <h3>Windows</h3>
                        <div class="version">v1.2.0 • Windows 10/11</div>
                        <div style="font-size: 13px; color: var(--text-muted); margin-bottom: 20px; line-height: 1.5;">Lightweight installer<br>Downloads .NET Runtime if needed</div>
                        <button onclick="openDownloadModal('windows', 'standard')" class="btn btn-secondary">
                            <svg class="btn-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"/>
                            </svg>
                            Download Lite Setup
                        </button>
                        <div style="font-size: 12px; color: var(--text-muted); margin-top: 12px;">~5 MB</div>
                    </div>
                    <div class="download-card fade-up" style="opacity: 0.7;">
                        <div class="os-icon">
                            <svg viewBox="0 0 24 24" fill="currentColor">
                                <path d="M18.71 19.5c-.83 1.24-1.71 2.45-3.05 2.47-1.34.03-1.77-.79-3.29-.79-1.53 0-2 .77-3.27.82-1.31.05-2.3-1.32-3.14-2.53C4.25 17 2.94 12.45 4.7 9.39c.87-1.52 2.43-2.48 4.12-2.51 1.28-.02 2.5.87 3.29.87.78 0 2.26-1.07 3.81-.91.65.03 2.47.26 3.64 1.98-.09.06-2.17 1.28-2.15 3.81.03 3.02 2.65 4.03 2.68 4.04-.03.07-.42 1.44-1.38 2.83M13 3.5c.73-.83 1.94-1.46 2.94-1.5.13 1.17-.34 2.35-1.04 3.19-.69.85-1.83 1.51-2.95 1.42-.15-1.15.41-2.35 1.05-3.11z"/>
                            </svg>
                        </div>
                        <h3>macOS</h3>
                        <div class="version">Coming Soon</div>
                        <div style="font-size: 13px; color: var(--text-muted); margin-bottom: 20px; line-height: 1.5;">&nbsp;<br>&nbsp;</div>
                        <button disabled class="btn btn-secondary" style="cursor: default;">
                            <svg class="btn-icon" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"/>
                            </svg>
                            macOS coming soon
                        </button>
                        <div style="font-size: 12px; color: var(--text-muted); margin-top: 12px;">&nbsp;</div>
                    </div>
                </div>
                <div class="download-note fade-up">
                    <div class="icon">
                        <svg fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"/>
                        </svg>
                    </div>
                    <p>
                        <strong>Safe & Secure</strong>
                        <span>No adware, no bundled software, no data collection. Open source coming soon.</span>
                    </p>
                </div>
                <div class="download-note fade-up" style="margin-top: 16px;">
                    <div class="icon" style="background: var(--primary-dark);">
                        <svg fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"/>
                        </svg>
                    </div>
                    <p>
                        <strong>Requires Microsoft .NET Desktop Runtime 9</strong>
                        <span>The Full Setup includes it — no internet needed. The Lite Setup will download it automatically. If you have trouble, <a href="https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-desktop-9.0.0-windows-x64-installer" target="_blank" rel="noopener" style="color: var(--primary); font-weight: 600; text-decoration: underline;">download .NET Desktop Runtime 9 manually</a> (64-bit, Windows 10/11).</span>
                    </p>
                </div>
            </div>
        </div>
    </section>
    
    <!-- FAQ Section -->
    <section class="faq" id="faq">
        <div class="container">
            <div class="section-header fade-up">
                <span class="section-label">FAQ</span>
                <h2>Frequently Asked Questions</h2>
            </div>
            <div class="faq-grid">
                <div class="faq-item fade-up">
                    <h3>Is Winwebp really free?</h3>
                    <p>Yes! Winwebp is 100% free forever. No trials, no watermarks, no hidden fees, no subscriptions. We believe everyone deserves access to professional-grade image optimization tools.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>What image formats can Winwebp convert?</h3>
                    <p>Winwebp converts PNG, JPG, JPEG, GIF, BMP, TIFF, and TIF images to WebP format. It supports batch conversion, so you can process hundreds of images at once.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>Does Winwebp work offline?</h3>
                    <p>Absolutely! Winwebp is a native desktop application that runs entirely on your computer. No internet connection required after installation.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>Will I lose image quality?</h3>
                    <p>You control the quality. Use the quality slider to balance file size and quality, or choose lossless mode for pixel-perfect conversions with no quality loss whatsoever.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>How do I use right-click conversion?</h3>
                    <p>After installing Winwebp, open it once and enable "Context Menu Integration" in settings. Then right-click any PNG or JPG file and select "Convert to WebP with Winwebp".</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>Is WebP supported by all browsers?</h3>
                    <p>WebP is now supported by all major browsers including Chrome, Firefox, Safari, Edge, and Opera. It covers over 97% of global web users.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>Can I resize images while converting?</h3>
                    <p>Yes! Winwebp includes powerful resize options: by percentage, max width/height, or exact dimensions. Create thumbnails, social media sizes, or any custom dimensions.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>Does Winwebp collect my data?</h3>
                    <p>Never. Winwebp doesn't collect any personal data, doesn't require an account, and doesn't phone home. Your images stay on your computer.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>Why do I need to enter my email to download?</h3>
                    <p>We send you a secure, time-limited download link rather than hosting a public file that could be tampered with or abused. This ensures you always get the authentic installer directly from us. If you opt in to the newsletter, we'll only send occasional update notifications — never spam. We never sell or share your email with third parties. No account creation, no passwords — just your email and one click.</p>
                </div>
                <div class="faq-item fade-up">
                    <h3>What is .NET Desktop Runtime 9 and why does Winwebp need it?</h3>
                    <p>Winwebp is built with Microsoft .NET 9, a trusted framework used by millions of applications. The installer will automatically download and install the .NET Desktop Runtime 9 for you. If it fails (e.g. due to network issues), you can <a href="https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-desktop-9.0.0-windows-x64-installer" target="_blank" rel="noopener" style="color: var(--primary); font-weight: 600;">download it manually from Microsoft</a> (64-bit, Windows 10/11) and then run the Winwebp installer again.</p>
                </div>
            </div>
        </div>
    </section>
    
    <!-- Partners Section -->
    <section style="padding: 60px 0; background: var(--bg-body); border-top: 1px solid var(--border-light);">
        <div class="container" style="text-align: center;">
            <p style="font-size: 14px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.08em; color: var(--text-muted); margin-bottom: 24px;">Official Web Design Partners</p>
            <div style="display: flex; justify-content: center; align-items: center; gap: 48px; flex-wrap: wrap;">
                <a href="https://www.joomlasrilanka.com" target="_blank" rel="noopener" style="text-decoration: none; color: var(--text-secondary); font-size: 20px; font-weight: 700; transition: color 0.3s; display: flex; align-items: center; gap: 10px;">
                    <span style="width: 40px; height: 40px; background: var(--gradient-main); border-radius: 10px; display: flex; align-items: center; justify-content: center; color: white; font-weight: 800; font-size: 16px;">J</span>
                    Web Design Company in Sri Lanka
                </a>
                <a href="https://mobiz.lk" target="_blank" rel="noopener" style="text-decoration: none; color: var(--text-secondary); font-size: 20px; font-weight: 700; transition: color 0.3s; display: flex; align-items: center; gap: 10px;">
                    <span style="width: 40px; height: 40px; background: var(--gradient-main); border-radius: 10px; display: flex; align-items: center; justify-content: center; color: white; font-weight: 800; font-size: 16px;">M</span>
                    Web Design Sri Lanka
                </a>
            </div>
        </div>
    </section>

    <!-- Footer -->
    <footer>
        <div class="container">
            <div class="footer-content">
                <div class="footer-brand">
                    <a href="#" class="logo">
                        <img src="img/logo.png" alt="Winwebp Logo" style="width: 44px; height: 44px; border-radius: 12px;">
                        <span class="logo-text">Win<span>webp</span></span>
                    </a>
                    <p>Free WebP converter by Mobiz International</p>
                </div>
                <div class="footer-links">
                    <a href="#features">Features</a>
                    <a href="#download">Download</a>
                    <a href="#faq">FAQ</a>
                    <a href="https://mobiz.lk" target="_blank" rel="noopener">Mobiz.lk</a>
                    <a href="https://www.joomlasrilanka.com" target="_blank" rel="noopener">Joomla Sri Lanka</a>
                    <a href="mailto:winwebp@mobiz.lk">Contact</a>
                </div>
            </div>
            <div class="footer-bottom">
                <p>© <?php echo date('Y'); ?> <a href="https://mobiz.lk" target="_blank" rel="noopener">Mobiz International Pvt Ltd</a> — Sri Lanka. All rights reserved. Made with ❤️ for the web community.</p>
                <p style="margin-top: 8px; font-size: 12px; color: var(--text-muted);">Deployed: <?php echo date('Y-m-d H:i:s T'); ?></p>
            </div>
        </div>
    </footer>
    
    <!-- Download Modal -->
    <div class="modal-overlay" id="downloadModal">
        <div class="modal">
            <!-- Form State -->
            <div id="modalForm">
                <div class="modal-icon">
                    <svg fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"/>
                    </svg>
                </div>
                <h3>Get Your Free Download</h3>
                <p>Enter your email and we'll send you the download link for <strong id="platformName">Windows</strong> (<span id="variantName">Full Setup</span>). No spam, ever.</p>
                
                <form id="downloadForm" onsubmit="submitDownloadForm(event)">
                    <input type="hidden" name="platform" id="platformInput" value="windows">
                    <input type="hidden" name="variant" id="variantInput" value="bundled">
                    
                    <div class="form-group">
                        <label for="email">Email Address</label>
                        <input type="email" id="email" name="email" placeholder="you@example.com" required>
                        <div class="form-error" id="emailError">Please enter a valid email address</div>
                    </div>
                    
                    <div class="checkbox-group">
                        <input type="checkbox" id="newsletter" name="newsletter" checked>
                        <label for="newsletter">
                            <strong>Subscribe to our newsletter</strong><br>
                            Get tips, updates, and exclusive tools for web optimization
                        </label>
                    </div>
                    
                    <button type="submit" class="btn btn-primary" id="submitBtn">
                        <span id="btnText">Send Download Link</span>
                        <div class="spinner hidden" id="btnSpinner"></div>
                    </button>
                </form>
            </div>
            
            <!-- Success State -->
            <div id="modalSuccess" class="modal-success hidden">
                <div class="success-icon">
                    <svg fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7"/>
                    </svg>
                </div>
                <h3>Check Your Email!</h3>
                <p>We've sent the download link to <strong id="sentEmail"></strong>. Check your inbox (and spam folder, just in case).</p>
                <button onclick="closeModal()" class="btn btn-secondary" style="margin-top: 20px;">Close</button>
            </div>
        </div>
    </div>
    
    <script>
        // Scroll Animation
        document.addEventListener('DOMContentLoaded', function() {
            const observer = new IntersectionObserver((entries) => {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('visible');
                    }
                });
            }, { threshold: 0.1 });
            
            document.querySelectorAll('.fade-up').forEach(el => observer.observe(el));
        });
        
        // Modal Functions
        let selectedPlatform = 'windows';
        let selectedVariant = 'bundled';

        function openDownloadModal(platform, variant) {
            selectedPlatform = platform;
            selectedVariant = variant || 'bundled';
            document.getElementById('platformInput').value = platform;
            document.getElementById('variantInput').value = selectedVariant;
            document.getElementById('platformName').textContent = platform === 'windows' ? 'Windows' : 'macOS';
            document.getElementById('variantName').textContent = selectedVariant === 'bundled' ? 'Full Setup' : 'Lite Setup';
            document.getElementById('downloadModal').classList.add('active');
            document.body.style.overflow = 'hidden';

            // Reset form state
            document.getElementById('modalForm').classList.remove('hidden');
            document.getElementById('modalSuccess').classList.add('hidden');
            document.getElementById('email').value = '';
            document.getElementById('emailError').classList.remove('visible');
            document.getElementById('email').classList.remove('error');
        }
        
        function closeModal() {
            document.getElementById('downloadModal').classList.remove('active');
            document.body.style.overflow = '';
        }
        
        // Close modal on overlay click
        document.getElementById('downloadModal').addEventListener('click', function(e) {
            if (e.target === this) {
                closeModal();
            }
        });
        
        // Close modal on Escape key
        document.addEventListener('keydown', function(e) {
            if (e.key === 'Escape') {
                closeModal();
            }
        });
        
        // Form Submission
        async function submitDownloadForm(e) {
            e.preventDefault();
            
            const email = document.getElementById('email').value.trim();
            const newsletter = document.getElementById('newsletter').checked;
            const platform = document.getElementById('platformInput').value;
            const variant = document.getElementById('variantInput').value;
            const submitBtn = document.getElementById('submitBtn');
            const btnText = document.getElementById('btnText');
            const btnSpinner = document.getElementById('btnSpinner');
            const emailError = document.getElementById('emailError');
            const emailInput = document.getElementById('email');
            
            // Validate email
            const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailRegex.test(email)) {
                emailInput.classList.add('error');
                emailError.classList.add('visible');
                return;
            }
            
            emailInput.classList.remove('error');
            emailError.classList.remove('visible');
            
            // Show loading state
            submitBtn.disabled = true;
            btnText.classList.add('hidden');
            btnSpinner.classList.remove('hidden');
            
            try {
                const response = await fetch('api/request-download.php', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    },
                    body: JSON.stringify({
                        email: email,
                        platform: platform,
                        variant: variant,
                        newsletter: newsletter
                    })
                });
                
                const data = await response.json();
                
                if (data.success) {
                    // Show success state
                    document.getElementById('sentEmail').textContent = email;
                    document.getElementById('modalForm').classList.add('hidden');
                    document.getElementById('modalSuccess').classList.remove('hidden');
                    
                    // Update download count
                    if (data.downloadCount) {
                        document.getElementById('download-count').textContent = data.downloadCount.toLocaleString() + '+';
                    }
                } else {
                    alert(data.message || 'Something went wrong. Please try again.');
                }
            } catch (error) {
                console.error('Error:', error);
                alert('Something went wrong. Please try again.');
            } finally {
                // Reset button state
                submitBtn.disabled = false;
                btnText.classList.remove('hidden');
                btnSpinner.classList.add('hidden');
            }
        }
    </script>
</body>
</html>
