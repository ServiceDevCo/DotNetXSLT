<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:m="http://www.oorsprong.org/websamples.countryinfo">
    <xsl:output method="html" indent="yes"/>

    <xsl:template match="/">
        <html>
            <head>
                <title>List of Continents</title>
            </head>
            <body>
                <h1>Continents</h1>
                <ul>
                    <xsl:for-each select="//m:tContinent">
                        <li>
                            <xsl:value-of select="m:sName"/>
                        </li>
                    </xsl:for-each>
                </ul>
            </body>
        </html>
    </xsl:template>
</xsl:stylesheet>
