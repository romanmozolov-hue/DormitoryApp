<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:output method="html" encoding="UTF-8" indent="yes"
              doctype-system="about:legacy-compat"/>

  <xsl:template match="/dormitory">
    <html lang="uk">
      <head>
        <meta charset="UTF-8"/>
        <title>Мешканці гуртожитку</title>
        <style>
          body { font-family: Segoe UI, Arial, sans-serif; margin: 24px; color: #222; }
          h1 { font-size: 22px; }
          table { border-collapse: collapse; width: 100%; }
          th, td { border: 1px solid #bbb; padding: 6px 10px; text-align: left; vertical-align: top; }
          th { background: #2b579a; color: #fff; }
          tr:nth-child(even) td { background: #f4f7fb; }
          .attrs { color: #555; font-size: 12px; }
          .total { margin-top: 12px; font-weight: bold; }
        </style>
      </head>
      <body>
        <h1>Мешканці гуртожитку: <xsl:value-of select="@name"/></h1>
        <table>
          <thead>
            <tr>
              <th>№</th>
              <th>ПІБ</th>
              <th>Факультет</th>
              <th>Кафедра</th>
              <th>Курс</th>
              <th>Проживання (гуртожиток, кімната, дати)</th>
              <th>Додаткові атрибути</th>
            </tr>
          </thead>
          <tbody>
            <xsl:for-each select="student">
              <xsl:sort select="fullName"/>
              <tr>
                <td><xsl:value-of select="position()"/></td>
                <td><xsl:value-of select="fullName"/></td>
                <td><xsl:value-of select="faculty"/></td>
                <td><xsl:value-of select="department"/></td>
                <td><xsl:value-of select="course"/></td>
                <td>
                  <xsl:for-each select="residence">
                    <div>
                      №<xsl:value-of select="hostel"/>, кімн. <xsl:value-of select="room"/>:
                      <xsl:value-of select="checkIn"/> — <xsl:value-of select="checkOut"/>
                    </div>
                  </xsl:for-each>
                </td>
                <td class="attrs">
                  <xsl:for-each select="@*">
                    <div><xsl:value-of select="name()"/> = <xsl:value-of select="."/></div>
                  </xsl:for-each>
                </td>
              </tr>
            </xsl:for-each>
          </tbody>
        </table>
        <div class="total">Усього записів: <xsl:value-of select="count(student)"/></div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
