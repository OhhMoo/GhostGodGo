const earlyCases = [
  {
    id: 'doryo',
    title: 'Dōryō comes to town',
    place: 'Daiyūzan Saijōji, Sagami, and Ekōin, Tokyo',
    date: '1870 request and 1871 exhibition',
    prompt: 'Under which heading would you file the request to bring Dōryō’s image to Tokyo?',
    account: 'In 1870 four leaders of the Yoyogi pilgrimage association asked Saijōji to lend its statue so devotees near the capital could worship Dōryō. The temple agreed. On the eleventh day of the eleventh month, association leaders and pilgrimage guides met at Iseya Kahyōe’s house and chose Ekōin as their preferred host.',
    extra: 'In his 1839 diary, Hara Masaoki recalled that an innkeeper had directed him to Saijōji, where he saw donated tengu masks. At the customary mountain festival, temple cooks carried rice up the steps backward while lay pilgrims watched from behind the monks.',
    outcome: 'The 1871 procession took three days to reach Ekōin from Sengakuji. A print shows a red tengu mask and the associations’ flags. The priests had changed Dōryō’s title from Daigongen to Daisatta, and crowds still came.',
    source: 'Duncan Ryūken Williams, The Other Side of Zen (2005), ch. 4, pp. 65–66 (festival), 77 (Hara’s diary), and 82 (request, procession, print, and change of title).',
    choices: {
      superstition: {
        entry: 'Flag claims about answered prayers for inquiry before recommending a restriction on the exhibition.',
        omission: 'A warning about promises of help loses the four organizers who arranged the loan.',
        delta: [1, -2, 1]
      },
      religion: {
        entry: 'Register the Yoyogi association alongside Saijōji as the party that asked to borrow the statue for worship.',
        omission: 'A register of worshippers leaves little room for a traveler who came on an innkeeper’s advice.',
        delta: [1, 2, -1]
      },
      state: {
        entry: 'Refer the proposed exhibition for consideration as a public rite and ask who would sponsor it.',
        omission: 'A heading for public rites can make the temple’s consent look like government approval.',
        delta: [-1, -2, 0]
      },
      folklore: {
        entry: 'Archive Hara’s account of the donated masks with the association’s request to bring Dōryō to town.',
        omission: 'A reader looking up a tengu custom could overlook why devotees wanted the image within reach.',
        delta: [0, 1, 1]
      }
    }
  },
  {
    id: 'sekien',
    title: 'A tengu in the branches',
    place: 'Edo publishers and the Ise reissue',
    date: '1776 first edition and 1805 printing',
    prompt: 'What does Sekien’s printed page give you grounds to classify?',
    account: 'Toriyama Sekien placed a feathered figure with a beak in a tree and labeled it Tengu. In the first volume of his 1776 picture book, a reader could find Tengu between Kodama and Yamabiko in the contents. The surviving copy on this desk was printed in 1805.',
    extra: 'A late Tokugawa scroll identifies a different figure as Dōryō. The Saijōji tradition describes Dōryō standing on a white fox amid flames, while Sekien’s figure perches in the branches.',
    outcome: 'Another publisher brought the book back into print in 1805. The copy preserves a picture that a publisher could sell again. The file supplies neither a purchaser’s testimony about the picture nor a Meiji reprint license.',
    source: 'Toriyama Sekien, Gazu Hyakki Yagyō, National Diet Library, Japan, PID 2553975, image 10 (1805 printing). Japandemonium Illustrated, trans. Hiroko Yoda and Matt Alt, pp. x, 6, 10. Williams, The Other Side of Zen, pp. 62–63, fig. 4.',
    choices: {
      superstition: {
        entry: 'Flag the plate for investigation and ask whether any purchaser attributed powers to the picture.',
        omission: 'Treating readers as suspects obscures the artist’s work of giving the figure a name and a page.',
        delta: [0, -1, 1]
      },
      religion: {
        entry: 'Ask for evidence of a congregation using this plate before entering it in a register of worship.',
        omission: 'A search for worshippers passes over the publisher who put the picture back on sale.',
        delta: [-1, 0, -1]
      },
      state: {
        entry: 'Refer the figure for consideration as a public cult image and request the name of its official sponsor.',
        omission: 'Reading Tengu as an official title mistakes a printed caption for evidence of public standing.',
        delta: [-2, -1, 0]
      },
      folklore: {
        entry: 'Archive the Tengu page under Sekien’s name and record the volume and both publication dates.',
        omission: 'A catalog entry preserves the artist’s tengu while leaving each reader’s reasons for buying it unknown.',
        delta: [1, 1, 1]
      }
    }
  },
  {
    id: 'satsuma',
    title: 'The tablets the surveyors had to save',
    place: 'Satsuma domain',
    date: 'Sixth month of 1869',
    prompt: 'How will you index Satsuma’s order to tear down temples and preserve the ancestors’ tablets inside?',
    account: 'In the sixth month of 1869 Satsuma authorities instructed surveyors destroying temples to save the mortuary tablets for installation in shrines. Each tablet carried a dead person’s name and posthumous title. That year the domain also outlawed the Buddhist Obon festival and instituted ancestral festivals at local shrines.',
    extra: 'Satsuma’s surveyor Ichiki admired earlier temple closures in Mito. In the 1840s a Mito hall could be recorded as empty even when a traveling priest used it at festival time.',
    outcome: 'Late in 1869 the ruling Shimazu family moved its memorial services to Tsurugake Shrine. New posthumous names were carved on the family gravestones, sometimes where Buddhist names had been cut away. The destination of an individual village family’s tablet is still an open question.',
    source: 'James Edward Ketelaar, Of Heretics and Martyrs in Meiji Japan (1990), ch. 2, pp. 49–50, 55 (Mito closures and Ichiki), and 60–61 (tablet order, Obon, Shimazu memorial services and gravestones).',
    choices: {
      superstition: {
        entry: 'Index Satsuma’s ban on Obon under suppression and copy out the exception requiring surveyors to preserve the tablets.',
        omission: 'A list of banned rites gives families little help in finding where the tablets went.',
        delta: [0, -2, 0]
      },
      religion: {
        entry: 'Record the Buddhist rites the priests had performed and recommend keeping their names with the temples they served.',
        omission: 'A temple register alone conceals the domain’s decision to put the tablets in shrines.',
        delta: [-1, 2, -1]
      },
      state: {
        entry: 'File the tablet transfer under public ancestral rites and name Satsuma as the authority that ordered it.',
        omission: 'The new shrine entry leaves out the Buddhist memorial services a family had known.',
        delta: [2, -1, 0]
      },
      folklore: {
        entry: 'Recommend copying the names on the tablets and recording the rites once held for their bearers.',
        omission: 'A description of changing customs could leave the surveyors and their orders out of the account.',
        delta: [0, 1, 1]
      }
    }
  },
  {
    id: 'sogoro',
    title: 'The ghost of Sakura',
    place: 'Hiratsuka',
    date: '1878',
    prompt: 'How should the file record a protest leader’s decision to build a shrine for Sōgorō?',
    account: 'In 1851 the bookseller Fujiokaya Yūzō recorded the crowds drawn by a kabuki production of Sōgorō’s story. He also copied versions of the story and the petition that Sōgorō was said to have taken to the shogun. In 1878 a protest leader in Hiratsuka built a shrine to worship the petitioner.',
    extra: 'An undated manuscript from Aizu-Wakamatsu calls Sōgorō the headman of Kami Iwabashi in the Sakura domain. Its telling gives his wife the words of the curse against the lord’s family after their children were condemned.',
    outcome: 'Historian Anne Walthall documents the 1878 shrine in 1991. Her account names neither the Hiratsuka founder nor an official who registered the shrine. The earlier accounts tell of a seventeenth-century grievance at Sakura.',
    source: 'Anne Walthall, “The Sakura Sogoro Story,” in Peasant Uprisings in Japan (1991), pp. 35, 44–47 (legend and variants), 37 (Hiratsuka shrine and Fujiokaya’s diary), and 242 n. 6 (historical sources for protesters’ uses of the story).',
    choices: {
      superstition: {
        entry: 'Refer claims that Sōgorō protects protesters for inquiry before proposing any restriction at Hiratsuka.',
        omission: 'The question of a spirit’s powers displaces the grievance that made Sōgorō a figure for protesters.',
        delta: [1, -2, 0]
      },
      religion: {
        entry: 'Enter the shrine as a place of worship and request testimony about the founder and its worshippers.',
        omission: 'Under shrine affairs, the founder’s role in a protest becomes hard to find.',
        delta: [0, 2, -1]
      },
      state: {
        entry: 'Refer Sōgorō’s shrine for consideration as a public memorial to a petitioner.',
        omission: 'Official commemoration would give a public sponsor credit for a shrine a local protest leader built.',
        delta: [-2, -1, -1]
      },
      folklore: {
        entry: 'Archive the Hiratsuka foundation alongside the diary’s accounts of how people retold Sōgorō’s petition.',
        omission: 'A file of stories can hide the fact that someone gave worshippers a physical place to honor him.',
        delta: [0, 1, 2]
      }
    }
  },
  {
    id: 'kokkuri',
    title: 'What tipped the tray?',
    place: 'Shinagawa, Tokyo, as described in an Osaka publication',
    date: '1886 manual and 1887 debate',
    prompt: 'Under which heading will you file the Shinagawa account of a tray that answered questions?',
    account: 'In an Osaka manual published in 1886, Kojima Hyakuzō wrote that geisha in Shinagawa attributed a tray’s movement to a fox or tanuki and called it kokkuri. He blamed the tilt of a tray held with one hand on a tired arm. He also taught readers a two-handed version and claimed that electricity in the body made it work.',
    extra: 'In 1887 the Buddhist reformer Inoue Enryō offered a different explanation. Players who expected an answer could move the apparatus with their hands without realizing it.',
    outcome: 'A popular book on kokkuri went through at least three printings in the course of the debate. Kojima’s account preserves his description of the Shinagawa players, whose own words and any police decision about their game are missing here.',
    source: 'Michael Dylan Foster, Pandemonium and Parade (2009), ch. 3, pp. 94, 104–106 (the popular book and its printings), 98–101 (Enryō on expectation and movement), and 107 (Kojima’s manual and his Shinagawa account).',
    choices: {
      superstition: {
        entry: 'Recommend caution about taking a tilt as an oracle and attach Enryō’s account of unconscious movement.',
        omission: 'A warning about divination leaves out Kojima’s invitation to try the game.',
        delta: [2, -1, 1]
      },
      religion: {
        entry: 'Ask whether any Shinagawa players treated the tray as part of a religious rite before proposing registration.',
        omission: 'Searching for a religious body can turn a writer’s hearsay about geisha into a claim of shared faith.',
        delta: [-1, 1, -1]
      },
      state: {
        entry: 'Recommend Enryō’s explanation for public instruction and enter his name beside the proposed lesson.',
        omission: 'Selecting an official explanation would hide the rival account of bodily electricity that readers could buy.',
        delta: [1, -1, 2]
      },
      folklore: {
        entry: 'Archive the rules of play and attribute the Shinagawa account to the Osaka author who printed it.',
        omission: 'A description of the game leaves unresolved how the players themselves understood an answer.',
        delta: [0, 2, 1]
      }
    }
  }
];
